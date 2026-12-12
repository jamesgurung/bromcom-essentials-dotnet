using System.Collections.Concurrent;

namespace BromcomEssentials.Tests.Infrastructure;

internal sealed class RecordingHttpMessageHandler(Func<RecordedRequest, CancellationToken, Task<HttpResponseMessage>> respond) : HttpMessageHandler
{
  private readonly ConcurrentQueue<RecordedRequest> _requests = new();

  public IReadOnlyList<RecordedRequest> Requests => [.. _requests];

  protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
  {
    var headers = request.Headers.ToDictionary(header => header.Key, header => string.Join(", ", header.Value), StringComparer.OrdinalIgnoreCase);
    if (request.Content is { } content)
    {
      foreach (var header in content.Headers)
        headers.Add(header.Key, string.Join(", ", header.Value));
    }

    var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
    var recorded = new RecordedRequest(request.Method, request.RequestUri!, headers, body);
    _requests.Enqueue(recorded);
    return await respond(recorded, cancellationToken);
  }
}
