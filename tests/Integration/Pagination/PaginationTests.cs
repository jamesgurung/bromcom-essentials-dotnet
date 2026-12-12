using System.Globalization;
using System.Net;
using System.Text.Json;

namespace BromcomEssentials.Tests.Integration.Pagination;

[Trait("Category", "Integration")]
[Trait("Feature", "Pagination")]
[Trait("Infrastructure", "InProcess")]
public sealed class PaginationTests
{
  private const int PageSize = 100_000;
  private static readonly string FirstFullPage = BuildPage(1, PageSize);

  private static string BuildPage(int firstId, int count) =>
    JsonSerializer.Serialize(new { success = true, data = Enumerable.Range(firstId, count).Select(id => new { entityID = id }) });

  [Theory]
  [InlineData(0, 1)]
  [InlineData(99_999, 1)]
  [InlineData(100_000, 2)]
  [InlineData(100_001, 2)]
  [InlineData(200_001, 3)]
  public async Task GetUdfData_PageSizeBoundary_PreservesFilterAndReturnsAllRowsInOrder(int totalRows, int expectedRequests)
  {
    var nextPage = 0;
    using var api = new TestApi(_ =>
    {
      var page = nextPage++;
      Assert.InRange(page, 0, expectedRequests - 1);
      var offset = page * PageSize;
      var count = Math.Min(PageSize, totalRows - offset);
      return TestApi.Json(page == 0 && count == PageSize ? FirstFullPage : BuildPage(offset + 1, count));
    });

    var rows = await api.School.GetUdfDataAsync(entityType: "Student", cancellationToken: TestContext.Current.CancellationToken);

    Assert.Equal(expectedRequests, api.Requests.Count);
    Assert.All(api.Requests, (request, page) =>
    {
      Assert.Equal(FormattableString.Invariant($"entityType='Student'{{page:{page}}}"), request.EntityFilter);
      Assert.Equal(HttpMethod.Get, request.Method);
      Assert.Equal("/v2/UserDefinedFieldsData", request.Path);
      Assert.Equal(TestApi.SchoolId.ToString(CultureInfo.InvariantCulture), request.Query("schoolId"));
    });
    Assert.Equal(Enumerable.Range(1, totalRows).ToArray(), rows.Select(row => row.Id).ToArray());
  }

  [Theory]
  [InlineData(false)]
  [InlineData(true)]
  public async Task GetUdfData_SecondPageRateLimited_PropagatesFailureWithoutReturningPartialData(bool schoolBound)
  {
    var calls = 0;
    using var api = new TestApi(_ => ++calls == 1
      ? TestApi.Json(FirstFullPage)
      : new HttpResponseMessage(HttpStatusCode.TooManyRequests));
    var token = TestContext.Current.CancellationToken;

    var error = await Assert.ThrowsAsync<HttpRequestException>(() => schoolBound
      ? api.School.GetUdfDataAsync(entityType: "Student", cancellationToken: token)
      : api.Client.GetUdfDataAsync(TestApi.SchoolId, entityType: "Student", cancellationToken: token));

    Assert.Equal(HttpStatusCode.TooManyRequests, error.StatusCode);
    api.AssertGets("/v2/UserDefinedFieldsData", "/v2/UserDefinedFieldsData");
    Assert.Equal(["entityType='Student'{page:0}", "entityType='Student'{page:1}"], api.Requests.Select(r => r.EntityFilter));
  }
}
