namespace BromcomEssentials.Tests.Integration.Attendance;

[Trait("Category", "Integration")]
[Trait("Infrastructure", "InProcess")]
[Trait("Feature", "Attendance")]
public class AttendanceReadTests
{
  private static readonly DateOnly Monday = new(2024, 4, 15);

  [Fact]
  public async Task GetAttendancePeriods_UnorderedAndIncompletePeriods_ReturnsDatedPeriodsInStartAndIdOrder()
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { calendarId = 2, startDate = "2024-04-15T13:30:00", endDate = "2024-04-15T14:30:00" },
      new { calendarId = 3, startDate = "invalid", endDate = "2024-04-15T14:30:00" },
      new { calendarId = 4, startDate = "2024-04-15T09:00:00", endDate = "2024-04-15T10:00:00" },
      new { calendarId = 5, startDate = "2024-04-15T09:00:00" },
      new { calendarId = 1, startDate = "2024-04-15T09:00:00", endDate = "2024-04-15T09:45:00" }));

    var periods = await api.Client.GetAttendancePeriodsAsync(TestApi.SchoolId, Monday, Monday, TestContext.Current.CancellationToken);

    api.AssertGets("/v2/Calendars");
    Assert.Equal([1, 4, 2], periods.Select(period => period.Id));
    Assert.Equal(new DateTime(2024, 4, 15, 9, 0, 0, DateTimeKind.Utc), periods[0].Start);
    Assert.Equal(new DateTime(2024, 4, 15, 9, 45, 0, DateTimeKind.Utc), periods[0].End);
  }

  [Fact]
  public async Task GetAttendances_UnorderedMarks_ReturnsSortedNamedPeriodsWithCleanedMarkDetails()
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { studentId = 2, calendarStartDate = "2024-04-15", periodDisplayName = "AM", mark = "/" },
      new { studentId = 1, calendarStartDate = "2024-04-16", periodDisplayName = "AM", mark = "L" },
      new { studentId = 1, calendarStartDate = "invalid", periodDisplayName = " PM ", mark = " I ", markSubCode = " ", modifiedBy = " " },
      new { studentId = 1, calendarStartDate = "2024-04-15T10:00:00", periodDisplayName = " AM ", mark = "C", markSubCode = " C2 ", attendanceComment = " Authorised ", modifiedBy = " Tutor " },
      new { studentId = 1, calendarStartDate = "2024-04-15", periodDisplayName = " ", mark = "I" }));

    var marks = await api.Client.GetAttendancesAsync(TestApi.SchoolId, Monday, Monday.AddDays(1), cancellationToken: TestContext.Current.CancellationToken);

    api.AssertGets("/v2/BasicAttendance");
    Assert.Equal([(1, Monday, "AM"), (1, Monday, "PM"), (1, Monday.AddDays(1), "AM"), (2, Monday, "AM")],
      marks.Select(mark => (mark.StudentId, mark.Date, mark.PeriodName)));
    Assert.Equal("C2", marks[0].Code);
    Assert.Equal(AttendanceCategory.AuthorisedAbsence, marks[0].Category);
    Assert.Equal("Authorised", marks[0].Comment);
    Assert.Equal("Tutor", marks[0].ModifiedBy);
    Assert.Equal("I", marks[1].Code);
    Assert.Null(marks[1].ModifiedBy);
  }

  [Fact]
  public async Task GetAttendancesByWeek_MixedSessions_OrdersStudentsAndMapsWeekdaySessionPairs()
  {
    using var api = new TestApi(_ => TestApi.Rows(new { studentId = 21 }, new
    {
      studentId = 12, monAM = "/", monPM = "B", tueAM = "I1", tuePM = "O", wedAM = "K", wedPM = "M",
      thuAM = "L", thuPM = "X", friAM = "?", friPM = " "
    }));

    var weeks = await api.Client.GetAttendancesByWeekAsync(TestApi.SchoolId, Monday, cancellationToken: TestContext.Current.CancellationToken);

    api.AssertGets("/v2/StudentAttendanceByWeek");
    Assert.Equal([12, 21], weeks.Select(week => week.StudentId));
    Assert.Equal(
    [
      (DayOfWeek.Monday, SessionType.AM, "/"), (DayOfWeek.Monday, SessionType.PM, "B"),
      (DayOfWeek.Tuesday, SessionType.AM, "I1"), (DayOfWeek.Tuesday, SessionType.PM, "O"),
      (DayOfWeek.Wednesday, SessionType.AM, "K"), (DayOfWeek.Wednesday, SessionType.PM, "M"),
      (DayOfWeek.Thursday, SessionType.AM, "L"), (DayOfWeek.Thursday, SessionType.PM, "X"),
      (DayOfWeek.Friday, SessionType.AM, "?"), (DayOfWeek.Friday, SessionType.PM, null)
    ], weeks[0].Attendances.Select(mark => (mark.DayOfWeek, mark.Session, mark.Code)));
  }
}
