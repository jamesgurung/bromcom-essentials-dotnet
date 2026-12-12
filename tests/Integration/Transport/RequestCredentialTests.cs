namespace BromcomEssentials.Tests.Integration.Transport;

[Trait("Category", "Integration")]
[Trait("Feature", "Transport")]
[Trait("Infrastructure", "InProcess")]
public sealed class RequestCredentialTests
{
  [Theory]
  [InlineData(false)]
  [InlineData(true)]
  public async Task Send_SharedHttpClient_UsesCallingClientsCredentials(bool write)
  {
    using var api = new TestApi();
    using var other = new BromcomClient("second-id", "second-secret", api.HttpClient);
    var token = TestContext.Current.CancellationToken;

    if (write)
    {
      await api.School.SetAttendanceAsync(7, 21, "/", 0, null, 9, token);
      await other.SetAttendanceAsync(TestApi.SchoolId, 7, 21, "/", 0, null, 9, token);
    }
    else
    {
      await api.School.GetPhotoIdsAsync(token);
      await other.GetPhotoIdsAsync(TestApi.SchoolId, token);
    }

    Assert.Collection(api.Requests,
      first =>
      {
        Assert.Equal(TestApi.ApplicationId, first.Headers["ApplicationId"]);
        Assert.Equal(TestApi.ApplicationSecret, first.Headers["ApplicationSecret"]);
      },
      second =>
      {
        Assert.Equal("second-id", second.Headers["ApplicationId"]);
        Assert.Equal("second-secret", second.Headers["ApplicationSecret"]);
      });
    Assert.All(api.Requests, request =>
    {
      Assert.Equal(write ? HttpMethod.Post : HttpMethod.Get, request.Method);
      Assert.Equal(write ? "/v2/Attendances" : "/v2/PersonPhotos", request.Path);
      Assert.Equal("https", request.Uri.Scheme);
      Assert.Equal("api.bromcomcloud.com", request.Uri.Host);
      Assert.Equal("application/json", request.Headers["Accept"]);
    });
  }

  [Fact]
  public async Task Download_DocumentThenPhoto_SendsPartnerCredentialsOnlyToApiHost()
  {
    using var api = new TestApi(request => request.Path == "/v2/StudentDocumentObject"
      ? TestApi.Json("""{"success":true,"data":{"content":"AQ=="}}""")
      : new HttpResponseMessage { Content = new ByteArrayContent([1]) });
    var token = TestContext.Current.CancellationToken;

    await api.School.GetStudentDocumentContentAsync(31, token);
    await api.School.GetPhotoAsync("synthetic-photo", token);

    Assert.Collection(api.Requests,
      document =>
      {
        Assert.Equal("/v2/StudentDocumentObject", document.Path);
        Assert.Equal("api.bromcomcloud.com", document.Uri.Host);
        Assert.Equal(TestApi.ApplicationId, document.Headers["ApplicationId"]);
        Assert.Equal(TestApi.ApplicationSecret, document.Headers["ApplicationSecret"]);
      },
      photo =>
      {
        Assert.Equal("/Nucleus/Framework/Components/Controls/ImageDisplay.ashx", photo.Path);
        Assert.Equal("cloudmis.bromcom.com", photo.Uri.Host);
        Assert.DoesNotContain("ApplicationId", photo.Headers.Keys, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain("ApplicationSecret", photo.Headers.Keys, StringComparer.OrdinalIgnoreCase);
      });
  }
}
