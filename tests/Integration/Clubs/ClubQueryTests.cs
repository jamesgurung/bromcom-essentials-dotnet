using System.Globalization;

namespace BromcomEssentials.Tests.Integration.Clubs;

[Trait("Category", "Integration")]
[Trait("Feature", "Clubs")]
[Trait("Infrastructure", "InProcess")]
public class ClubQueryTests
{
  [Theory]
  [InlineData("2024-02-29", " and clubStartDate<'2024-03-01T00:00:00'")]
  [InlineData("2024-12-31", " and clubStartDate<'2025-01-01T00:00:00'")]
  [InlineData("9999-12-31", "")]
  public async Task GetClubs_InclusiveRange_RequestsOverlappingClubsForBoundSchool(string endDate, string upperBound)
  {
    using var api = new TestApi();

    await api.School.GetClubsAsync(new DateOnly(2024, 2, 29), DateOnly.ParseExact(endDate, "yyyy-MM-dd", CultureInfo.InvariantCulture),
      TestContext.Current.CancellationToken);

    var request = Assert.Single(api.Requests);
    Assert.Equal(HttpMethod.Get, request.Method);
    Assert.Equal("/v2/ClubDetails", request.Path);
    Assert.Equal(TestApi.SchoolId.ToString(CultureInfo.InvariantCulture), request.Query("schoolId"));
    Assert.Equal($"(clubEndDate>='2024-02-29T00:00:00' or isnull(clubEndDate,'')=''){upperBound}{{page:0}}", request.EntityFilter);
  }

  [Fact]
  public async Task GetClubs_NoDateRange_RequestsClubsActiveTodayInUtc()
  {
    using var api = new TestApi();
    var before = DateOnly.FromDateTime(DateTime.UtcNow);

    await api.School.GetClubsAsync(TestContext.Current.CancellationToken);

    var after = DateOnly.FromDateTime(DateTime.UtcNow);
    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/ClubDetails", request.Path);
    Assert.Equal(TestApi.SchoolId.ToString(CultureInfo.InvariantCulture), request.Query("schoolId"));
    var expected = new[] { before, after }.Select(day => FormattableString.Invariant(
      $"(clubEndDate>='{day:yyyy-MM-dd}T00:00:00' or isnull(clubEndDate,'')='') and clubStartDate<'{day.AddDays(1):yyyy-MM-dd}T00:00:00'{{page:0}}"));
    Assert.Contains(expected, filter => string.Equals(filter, request.EntityFilter, StringComparison.OrdinalIgnoreCase));
  }

  [Theory]
  [InlineData(null, "")]
  [InlineData(new[] { 7 }, " and (studentID=7)")]
  [InlineData(new[] { 9, 7, 9 }, " and (studentID=9 or studentID=7)")]
  public async Task GetClubAttendances_StudentFilter_RequestsSingleDayAndDistinctStudents(int[]? ids, string studentFilter)
  {
    using var api = new TestApi();

    await api.School.GetClubAttendancesAsync(new DateOnly(2024, 2, 29), studentIds: ids,
      cancellationToken: TestContext.Current.CancellationToken);

    var request = Assert.Single(api.Requests);
    Assert.Equal(HttpMethod.Get, request.Method);
    Assert.Equal("/v2/ClubStudentsAndAttendance", request.Path);
    Assert.Equal(TestApi.SchoolId.ToString(CultureInfo.InvariantCulture), request.Query("schoolId"));
    Assert.Equal($"attendanceDate>='2024-02-29T00:00:00' and attendanceDate<'2024-03-01T00:00:00'{studentFilter}{{page:0}}", request.EntityFilter);
  }

  [Theory]
  [InlineData("2025-01-01", " and attendanceDate<'2025-01-02T00:00:00'")]
  [InlineData("9999-12-31", "")]
  public async Task GetClubAttendances_ExplicitRange_IncludesEntireEndDate(string endDate, string upperBound)
  {
    using var api = new TestApi();

    await api.Client.GetClubAttendancesAsync(912, new DateOnly(2024, 12, 31),
      DateOnly.ParseExact(endDate, "yyyy-MM-dd", CultureInfo.InvariantCulture), cancellationToken: TestContext.Current.CancellationToken);

    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/ClubStudentsAndAttendance", request.Path);
    Assert.Equal("912", request.Query("schoolId"));
    Assert.Equal($"attendanceDate>='2024-12-31T00:00:00'{upperBound}{{page:0}}", request.EntityFilter);
  }
}
