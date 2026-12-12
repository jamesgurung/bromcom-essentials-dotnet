namespace BromcomEssentials.Tests.Integration.Attendance;

[Trait("Category", "Integration")]
[Trait("Feature", "Attendance")]
[Trait("Infrastructure", "InProcess")]
public class AttendanceCategoryTests
{
  [Theory]
  [InlineData(null, AttendanceCategory.NotEntered)]
  [InlineData("", AttendanceCategory.NotEntered)]
  [InlineData(" ", AttendanceCategory.NotEntered)]
  [InlineData("/", AttendanceCategory.Present)]
  [InlineData("\\", AttendanceCategory.Present)]
  [InlineData("L", AttendanceCategory.Present)]
  [InlineData("B", AttendanceCategory.ApprovedEducationalActivity)]
  [InlineData("K", AttendanceCategory.ApprovedEducationalActivity)]
  [InlineData("P", AttendanceCategory.ApprovedEducationalActivity)]
  [InlineData("V", AttendanceCategory.ApprovedEducationalActivity)]
  [InlineData("W", AttendanceCategory.ApprovedEducationalActivity)]
  [InlineData("C", AttendanceCategory.AuthorisedAbsence)]
  [InlineData("C2", AttendanceCategory.AuthorisedAbsence)]
  [InlineData("E", AttendanceCategory.AuthorisedAbsence)]
  [InlineData("I", AttendanceCategory.AuthorisedAbsence)]
  [InlineData("J", AttendanceCategory.AuthorisedAbsence)]
  [InlineData("M", AttendanceCategory.AuthorisedAbsence)]
  [InlineData("R", AttendanceCategory.AuthorisedAbsence)]
  [InlineData("S", AttendanceCategory.AuthorisedAbsence)]
  [InlineData("T", AttendanceCategory.AuthorisedAbsence)]
  [InlineData("G", AttendanceCategory.UnauthorisedAbsence)]
  [InlineData("N", AttendanceCategory.UnauthorisedAbsence)]
  [InlineData("O", AttendanceCategory.UnauthorisedAbsence)]
  [InlineData("U", AttendanceCategory.UnauthorisedAbsence)]
  [InlineData("D", AttendanceCategory.NotPossibleAttendance)]
  [InlineData("Q", AttendanceCategory.NotPossibleAttendance)]
  [InlineData("X", AttendanceCategory.NotPossibleAttendance)]
  [InlineData("Y", AttendanceCategory.NotPossibleAttendance)]
  [InlineData("Z", AttendanceCategory.NotPossibleAttendance)]
  [InlineData("#", AttendanceCategory.NotPossibleAttendance)]
  [InlineData("unknown", AttendanceCategory.Invalid)]
  [InlineData("?", AttendanceCategory.Invalid)]
  public async Task GetAttendancesByWeek_SessionCode_ReturnsAttendanceCategory(string? code, AttendanceCategory expected)
  {
    using var api = new TestApi(_ => TestApi.Rows(new { studentId = 31, monAM = code }));
    var weeks = await api.Client.GetAttendancesByWeekAsync(TestApi.SchoolId, new DateOnly(2024, 2, 29),
      cancellationToken: TestContext.Current.CancellationToken);

    api.AssertGets("/v2/StudentAttendanceByWeek");
    var mondayMorning = Assert.Single(weeks).Attendances[0];
    Assert.Equal(expected, mondayMorning.Category);
    Assert.Equal(expected == AttendanceCategory.NotEntered ? null : code, mondayMorning.Code);
  }

  [Theory]
  [InlineData("X", null, "?", 0)]
  [InlineData("I", "U", null, 0)]
  [InlineData("/", "B", "Y", 10000)]
  [InlineData("K", "L", "O", 6667)]
  public async Task GetAttendancesByWeek_CountableMarks_ComputesRoundedAttendancePercentage(
    string am, string? pm, string? nextAm, int expectedHundredths)
  {
    using var api = new TestApi(_ => TestApi.Rows(new { studentId = 31, monAM = am, monPM = pm, tueAM = nextAm }));
    var weeks = await api.Client.GetAttendancesByWeekAsync(TestApi.SchoolId, new DateOnly(2024, 2, 29),
      cancellationToken: TestContext.Current.CancellationToken);

    api.AssertGets("/v2/StudentAttendanceByWeek");
    Assert.Equal(expectedHundredths / 100m, Assert.Single(weeks).Percentage);
  }
}
