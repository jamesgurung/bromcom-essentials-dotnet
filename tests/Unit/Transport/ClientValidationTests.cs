namespace BromcomEssentials.Tests.Unit.Transport;

[Trait("Category", "Unit")]
[Trait("Feature", "Transport")]
public sealed class ClientValidationTests
{
  [Theory]
  [InlineData(false)]
  [InlineData(true)]
  public async Task Dispose_OwnedHttpClient_RejectsEvenEmptySelections(bool schoolBound)
  {
    var token = TestContext.Current.CancellationToken;
    if (schoolBound)
    {
      var school = new SchoolBromcomClient(TestApi.ApplicationId, TestApi.ApplicationSecret, TestApi.SchoolId);
      school.Dispose();
      await Assert.ThrowsAsync<ObjectDisposedException>(() => school.GetExamUnitsAsync([], cancellationToken: token));
    }
    else
    {
      var client = new BromcomClient(TestApi.ApplicationId, TestApi.ApplicationSecret);
      client.Dispose();
      await Assert.ThrowsAsync<ObjectDisposedException>(() => client.GetExamUnitsAsync(TestApi.SchoolId, [], cancellationToken: token));
    }
  }

  public static MatrixTheoryData<bool, string, string?> BlankCredentials =>
    new([false, true], ["applicationId", "applicationSecret"], [null, "", "  ", "\t"]);

  [Theory]
  [MemberData(nameof(BlankCredentials))]
  public void Construct_BlankCredential_IdentifiesInvalidParameter(bool schoolBound, string parameter, string? value)
  {
    using var api = new TestApi();
    var id = parameter == "applicationId" ? value : "synthetic-id";
    var secret = parameter == "applicationSecret" ? value : TestApi.ApplicationSecret;

    if (schoolBound)
      Assert.Throws<ArgumentException>(parameter, () => new SchoolBromcomClient(id!, secret!, TestApi.SchoolId, api.HttpClient));
    else
      Assert.Throws<ArgumentException>(parameter, () => new BromcomClient(id!, secret!, api.HttpClient));
    Assert.Empty(api.Requests);
  }

  [Theory]
  [InlineData(0)]
  [InlineData(-1)]
  public void ConstructSchoolClient_NonPositiveSchoolId_RejectsId(int schoolId)
  {
    using var api = new TestApi();

    Assert.Throws<ArgumentOutOfRangeException>(nameof(schoolId),
      () => new SchoolBromcomClient(TestApi.ApplicationId, TestApi.ApplicationSecret, schoolId, api.HttpClient));
    Assert.Empty(api.Requests);
  }

  [Theory]
  [InlineData(0)]
  [InlineData(-1)]
  public async Task GetPhotoIds_NonPositiveSchoolId_RejectsIdBeforeSending(int schoolId)
  {
    using var api = new TestApi();

    await Assert.ThrowsAsync<ArgumentOutOfRangeException>(nameof(schoolId),
      () => api.Client.GetPhotoIdsAsync(schoolId, TestContext.Current.CancellationToken));
    Assert.Empty(api.Requests);
  }
}
