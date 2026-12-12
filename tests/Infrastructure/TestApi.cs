using System.Net;
using System.Text;
using System.Text.Json;

namespace BromcomEssentials.Tests.Infrastructure;

internal sealed class TestApi : IDisposable
{
  public const int SchoolId = 173;
  public const string ApplicationId = "synthetic-app";
  public const string ApplicationSecret = "synthetic-secret";

  private readonly RecordingHttpMessageHandler _handler;
  public HttpClient HttpClient { get; }
  public BromcomClient Client { get; }
  public SchoolBromcomClient School { get; }
  public IReadOnlyList<RecordedRequest> Requests => _handler.Requests;

  public TestApi() : this(_ => Rows()) { }

  public TestApi(Func<RecordedRequest, HttpResponseMessage> respond) : this((request, _) => Task.FromResult(respond(request))) { }

  public TestApi(Func<RecordedRequest, CancellationToken, Task<HttpResponseMessage>> respond)
  {
    _handler = new(respond);
    HttpClient = new(_handler);
    Client = new(ApplicationId, ApplicationSecret, HttpClient);
    School = new(ApplicationId, ApplicationSecret, SchoolId, HttpClient);
  }

  // Compare after the operation, including duplicates, so concurrent lookups may finish
  // in any order and caught transport exceptions cannot hide unexpected requests.
  public void AssertGets(params string[] paths)
  {
    var requests = Requests;
    Assert.Equal(paths.Order(StringComparer.Ordinal), requests.Select(r => r.Path).Order(StringComparer.Ordinal));
    Assert.All(requests, request =>
    {
      Assert.Equal(HttpMethod.Get, request.Method);
      Assert.Equal("https://api.bromcomcloud.com", request.Uri.GetLeftPart(UriPartial.Authority));
    });
  }

  public static HttpResponseMessage Rows(params object[] rows) => Json(JsonSerializer.Serialize(new { success = true, data = rows }));

  public static HttpResponseMessage Json(string rawJson) => new(HttpStatusCode.OK)
  {
    Content = new StringContent(rawJson, Encoding.UTF8, "application/json")
  };

  public void Dispose()
  {
    School.Dispose();
    Client.Dispose();
    HttpClient.Dispose();
  }
}
