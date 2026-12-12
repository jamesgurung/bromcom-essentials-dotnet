using System.Web;

namespace BromcomEssentials.Tests.Infrastructure;

internal sealed record RecordedRequest(HttpMethod Method, Uri Uri, IReadOnlyDictionary<string, string> Headers, string? Body)
{
  public string Path => Uri.AbsolutePath;
  public string EntityFilter => Query("entityFilter") ?? throw new InvalidOperationException($"Missing entityFilter on {Path}.");
  public string? Query(string name) => HttpUtility.ParseQueryString(Uri.Query)[name];
}
