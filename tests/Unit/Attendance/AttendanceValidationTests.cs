namespace BromcomEssentials.Tests.Unit.Attendance;

[Trait("Category", "Unit")]
[Trait("Feature", "Attendance")]
public class AttendanceValidationTests
{
  private static readonly DateOnly LeapDay = new(2024, 2, 29);

  [Theory]
  [InlineData(true, false)]
  [InlineData(false, true)]
  [InlineData(true, true)]
  public async Task GetAttendances_EmptyCollection_ReturnsNoMarksWithoutRequest(bool emptyPeriods, bool emptyStudents)
  {
    using var api = new TestApi();
    var marks = await api.School.GetAttendancesAsync(LeapDay, periodNames: emptyPeriods ? [] : null,
      studentIds: emptyStudents ? [] : null, cancellationToken: TestContext.Current.CancellationToken);

    Assert.Empty(marks);
    Assert.Empty(api.Requests);
  }

  [Fact]
  public async Task GetAttendancesByWeek_EmptyStudents_ReturnsNoWeeksWithoutRequest()
  {
    using var api = new TestApi();
    var weeks = await api.School.GetAttendancesByWeekAsync(LeapDay, [], TestContext.Current.CancellationToken);

    Assert.Empty(weeks);
    Assert.Empty(api.Requests);
  }

  [Theory]
  [InlineData("periods")]
  [InlineData("marks")]
  public async Task ReadAttendance_ReversedRange_RejectsEndDateBeforeRequest(string read)
  {
    using var api = new TestApi();
    var yesterday = LeapDay.AddDays(-1);
    var token = TestContext.Current.CancellationToken;
    await Assert.ThrowsAsync<ArgumentOutOfRangeException>("endDate", () => read == "periods"
      ? (Task)api.School.GetAttendancePeriodsAsync(LeapDay, yesterday, token)
      : api.School.GetAttendancesAsync(LeapDay, yesterday, cancellationToken: token));
    Assert.Empty(api.Requests);
  }
}
