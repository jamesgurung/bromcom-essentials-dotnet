namespace BromcomEssentials.Tests.Integration.Transport;

[Trait("Category", "Integration")]
[Trait("Feature", "Transport")]
[Trait("Infrastructure", "InProcess")]
public sealed class ClientLifetimeTests
{
  [Theory]
  [InlineData(nameof(SchoolBromcomClient.GetPhotoIdsAsync), "/v2/PersonPhotos")]
  [InlineData(nameof(SchoolBromcomClient.SetAttendanceAsync), "/v2/Attendances")]
  [InlineData(nameof(SchoolBromcomClient.GetPhotoAsync), "/Nucleus/Framework/Components/Controls/ImageDisplay.ashx")]
  [InlineData(nameof(SchoolBromcomClient.GetStudentDocumentContentAsync), "/v2/StudentDocumentObject")]
  public async Task Send_CancelledWhileHandlerIsRunning_PropagatesCancellation(string operation, string path)
  {
    var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    using var api = new TestApi(async (_, token) =>
    {
      entered.SetResult();
      await Task.Delay(Timeout.InfiniteTimeSpan, token);
      return TestApi.Rows();
    });
    var testToken = TestContext.Current.CancellationToken;
    using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(testToken);

    var pending = operation switch
    {
      nameof(SchoolBromcomClient.GetPhotoIdsAsync) => api.School.GetPhotoIdsAsync(cancellation.Token),
      nameof(SchoolBromcomClient.SetAttendanceAsync) => api.School.SetAttendanceAsync(7, 21, "/", 0, null, 9, cancellation.Token),
      nameof(SchoolBromcomClient.GetPhotoAsync) => api.School.GetPhotoAsync("synthetic-photo", cancellation.Token),
      nameof(SchoolBromcomClient.GetStudentDocumentContentAsync) => api.School.GetStudentDocumentContentAsync(31, cancellation.Token),
      _ => throw new ArgumentOutOfRangeException(nameof(operation))
    };
    await entered.Task.WaitAsync(TimeSpan.FromSeconds(10), testToken);
    await cancellation.CancelAsync();

    await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending.WaitAsync(TimeSpan.FromSeconds(10), testToken));
    Assert.Equal(path, Assert.Single(api.Requests).Path);
  }

  [Theory]
  [InlineData(false)]
  [InlineData(true)]
  public async Task Dispose_InjectedHttpClient_RejectsSdkCallsAndLeavesHttpClientUsable(bool schoolBound)
  {
    using var api = new TestApi();
    var token = TestContext.Current.CancellationToken;
    IDisposable client = schoolBound ? api.School : api.Client;

    client.Dispose();
    client.Dispose();

    await Assert.ThrowsAsync<ObjectDisposedException>(() =>
      schoolBound ? api.School.GetPhotoIdsAsync(token) : api.Client.GetPhotoIdsAsync(TestApi.SchoolId, token));
    Assert.Empty(api.Requests);

    using var response = await api.HttpClient.GetAsync(new Uri("https://example.invalid/probe"), token);
    Assert.True(response.IsSuccessStatusCode);
    Assert.Equal("/probe", Assert.Single(api.Requests).Path);
  }
}
