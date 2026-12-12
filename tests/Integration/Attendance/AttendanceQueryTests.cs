using System.Globalization;

namespace BromcomEssentials.Tests.Integration.Attendance;

[Trait("Category", "Integration")]
[Trait("Feature", "Attendance")]
[Trait("Infrastructure", "InProcess")]
public class AttendanceQueryTests
{
  private static readonly DateOnly LeapDay = new(2024, 2, 29);

  [Theory]
  [InlineData(null, "startDate>='2024-02-29T00:00:00'")]
  [InlineData("2024-02-29", "startDate>='2024-02-29T00:00:00' and startDate<'2024-03-01T00:00:00'")]
  [InlineData("2024-12-31", "startDate>='2024-02-29T00:00:00' and startDate<'2025-01-01T00:00:00'")]
  [InlineData("9999-12-31", "startDate>='2024-02-29T00:00:00'")]
  public async Task GetAttendancePeriods_EndBoundary_SelectsInclusiveCalendarDates(string? end, string filter)
  {
    using var api = new TestApi();
    DateOnly? endDate = end is null ? null : DateOnly.ParseExact(end, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    await api.School.GetAttendancePeriodsAsync(LeapDay, endDate, TestContext.Current.CancellationToken);

    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/Calendars", request.Path);
    Assert.Equal(TestApi.SchoolId.ToString(CultureInfo.InvariantCulture), request.Query("schoolId"));
    Assert.Equal(filter + "{page:0}", request.EntityFilter);
  }

  [Theory]
  [InlineData(false, false, "")]
  [InlineData(true, false, " and (periodDisplayName='Tutor''s AM' or periodDisplayName='PM')")]
  [InlineData(false, true, " and (studentID=21 or studentID=34)")]
  [InlineData(true, true, " and (periodDisplayName='Tutor''s AM' or periodDisplayName='PM') and (studentID=21 or studentID=34)")]
  public async Task GetAttendances_OptionalFilters_RequestsOneDayAndDistinctValues(bool periods, bool students, string suffix)
  {
    using var api = new TestApi();
    await api.School.GetAttendancesAsync(LeapDay, periodNames: periods ? ["Tutor's AM", "PM", "Tutor's AM"] : null,
      studentIds: students ? [21, 34, 21] : null, cancellationToken: TestContext.Current.CancellationToken);

    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/BasicAttendance", request.Path);
    Assert.Equal(TestApi.SchoolId.ToString(CultureInfo.InvariantCulture), request.Query("schoolId"));
    Assert.Equal("calendarStartDate>='2024-02-29T00:00:00' and calendarStartDate<'2024-03-01T00:00:00'" + suffix + "{page:0}", request.EntityFilter);
  }

  [Theory]
  [InlineData(false, "")]
  [InlineData(true, " and (studentID=21 or studentID=34)")]
  public async Task GetAttendancesByWeek_OptionalStudents_RequestsWeekContainingNoon(bool filtered, string suffix)
  {
    using var api = new TestApi();
    await api.School.GetAttendancesByWeekAsync(LeapDay, filtered ? [21, 34, 21] : null, TestContext.Current.CancellationToken);

    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/StudentAttendanceByWeek", request.Path);
    Assert.Equal(TestApi.SchoolId.ToString(CultureInfo.InvariantCulture), request.Query("schoolId"));
    Assert.Equal("startDate<='2024-02-29T12:00:00' and endDate>='2024-02-29T12:00:00'" + suffix + "{page:0}", request.EntityFilter);
  }
}
