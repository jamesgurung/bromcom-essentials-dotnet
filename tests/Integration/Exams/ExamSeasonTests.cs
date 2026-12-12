using System.Globalization;

namespace BromcomEssentials.Tests.Integration.Exams;

[Trait("Category", "Integration")]
[Trait("Feature", "Exams")]
[Trait("Infrastructure", "InProcess")]
public class ExamSeasonTests
{
  [Theory]
  [InlineData(null, "{page:0}")]
  [InlineData("2024-02-29", "startDate>='2024-02-29T00:00:00'{page:0}")]
  [InlineData("9999-12-31", "startDate>='9999-12-31T00:00:00'{page:0}")]
  public async Task GetExamSeasons_StartDate_SendsInclusiveLowerBound(string? start, string expectedFilter)
  {
    using var api = new TestApi();
    var startDate = start is null ? (DateOnly?)null : DateOnly.ParseExact(start, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    await api.School.GetExamSeasonsAsync(startDate, TestContext.Current.CancellationToken);

    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/Seasons", request.Path);
    Assert.Equal("173", request.Query("schoolId"));
    Assert.Equal(expectedFilter, request.EntityFilter);
  }

  [Theory]
  [InlineData(null, "2024-02-29", "2024-05-31")]
  [InlineData(10, null, "2024-05-31")]
  [InlineData(10, "2024-02-30", "2024-05-31")]
  [InlineData(10, "2024-02-29", null)]
  [InlineData(10, "2024-02-29", "2024-05-32")]
  public async Task GetExamSeasons_RowMissingIdOrValidDates_OmitsSeason(int? id, string? start, string? end)
  {
    using var api = new TestApi(_ => TestApi.Rows(new { seasonID = id, startDate = start, endDate = end }));

    var seasons = await api.Client.GetExamSeasonsAsync(72, cancellationToken: TestContext.Current.CancellationToken);

    api.AssertGets("/v2/Seasons");
    Assert.Empty(seasons);
  }

  [Fact]
  public async Task GetExamSeasons_UnsortedRows_MapsAndSortsByStartDateThenId()
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { seasonID = 3, seasonDescription = " Summer ", startDate = "2024-06-01", endDate = "2024-08-31" },
      new { seasonID = 2, seasonDescription = " Spring ", startDate = "2024-02-29", endDate = "2024-05-31" },
      new { seasonID = 1, seasonDescription = " Early ", startDate = "2024-02-29T07:30:00", endDate = "2024-04-01T17:45:00" }));

    var seasons = await api.Client.GetExamSeasonsAsync(72, cancellationToken: TestContext.Current.CancellationToken);

    api.AssertGets("/v2/Seasons");
    Assert.Equal([1, 2, 3], seasons.Select(season => season.Id));
    Assert.Equal("Early", seasons[0].Description);
    Assert.Equal(new DateOnly(2024, 2, 29), seasons[0].StartDate);
    Assert.Equal(new DateOnly(2024, 4, 1), seasons[0].EndDate);
  }
}
