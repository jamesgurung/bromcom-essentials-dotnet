using System.Net;
using System.Text.Json;

namespace BromcomEssentials.Tests.Integration.Transport;

[Trait("Category", "Integration")]
[Trait("Feature", "Transport")]
[Trait("Infrastructure", "InProcess")]
public sealed class TransportFailureTests
{
  [Theory]
  [InlineData(HttpStatusCode.Unauthorized)]
  [InlineData(HttpStatusCode.Forbidden)]
  [InlineData(HttpStatusCode.BadRequest)]
  [InlineData(HttpStatusCode.TooManyRequests)]
  [InlineData(HttpStatusCode.InternalServerError)]
  public async Task GetPhotoIds_UnsuccessfulHttpStatus_ReportsStatusPathAndBody(HttpStatusCode status)
  {
    using var api = new TestApi(_ => new HttpResponseMessage(status) { Content = new StringContent("synthetic error detail") });

    var error = await Assert.ThrowsAsync<HttpRequestException>(() => api.School.GetPhotoIdsAsync(TestContext.Current.CancellationToken));

    Assert.Equal(status, error.StatusCode);
    Assert.Contains("/v2/PersonPhotos", error.Message, StringComparison.Ordinal);
    Assert.Contains("synthetic error detail", error.Message, StringComparison.Ordinal);
    api.AssertGets("/v2/PersonPhotos");
  }

  [Fact]
  public async Task SetAttendance_TransportFails_PropagatesHttpRequestException()
  {
    using var api = new TestApi(_ => throw new HttpRequestException("synthetic connection failure"));

    var error = await Assert.ThrowsAsync<HttpRequestException>(() =>
      api.School.SetAttendanceAsync(7, 21, "/", 0, null, 9, TestContext.Current.CancellationToken));

    Assert.Contains("synthetic connection failure", error.Message, StringComparison.Ordinal);
    Assert.Null(error.StatusCode);
    var request = Assert.Single(api.Requests);
    Assert.Equal(HttpMethod.Post, request.Method);
    Assert.Equal("/v2/Attendances", request.Path);
  }

  [Theory]
  [InlineData(false, "", "Invalid JSON")]
  [InlineData(false, "{", "Invalid JSON")]
  [InlineData(false, """{"success":true,"data":{}}""", "Invalid JSON")]
  [InlineData(false, "null", "Empty response payload")]
  [InlineData(false, """{"success":false,"data":[]}""", "success=false")]
  [InlineData(false, """{"success":true,"data":null}""", "data was null")]
  [InlineData(false, """{"success":true}""", "data was null")]
  [InlineData(true, "{", "Invalid JSON")]
  [InlineData(true, """{"success":true,"data":{"content":"%invalid%"}}""", "Invalid JSON")]
  [InlineData(true, "null", "Empty response payload")]
  [InlineData(true, """{"success":false,"data":null}""", "success=false")]
  [InlineData(true, """{"success":true,"data":null}""", "data was null")]
  [InlineData(true, """{"success":true,"data":{"content":null}}""", "content was null")]
  [InlineData(true, """{"success":true,"data":{}}""", "content was null")]
  public async Task Read_InvalidEnvelope_ReportsReasonAndEndpoint(bool document, string json, string reason)
  {
    using var api = new TestApi(_ => TestApi.Json(json));
    var token = TestContext.Current.CancellationToken;
    var path = document ? "/v2/StudentDocumentObject" : "/v2/PersonPhotos";

    var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
      document ? (Task)api.School.GetStudentDocumentContentAsync(31, token) : api.School.GetPhotoIdsAsync(token));

    api.AssertGets(path);
    Assert.Contains(reason, error.Message, StringComparison.Ordinal);
    Assert.Contains(path, error.Message, StringComparison.Ordinal);
    if (reason == "Invalid JSON")
      Assert.IsType<JsonException>(error.InnerException);
  }
}
