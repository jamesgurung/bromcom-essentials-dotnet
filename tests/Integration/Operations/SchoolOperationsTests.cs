using System.Globalization;

namespace BromcomEssentials.Tests.Integration.Operations;

[Trait("Category", "Integration")]
[Trait("Feature", "Operations")]
[Trait("Infrastructure", "InProcess")]
public sealed class SchoolOperationsTests
{
  private static readonly DateOnly LeapDay = new(2024, 2, 29);

  [Fact]
  public async Task GetClasses_ActiveAtCurrentUtcTime_ReturnsCleanNamesOrderedByNameThenId()
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { classID = 3, className = " Science " },
      new { classID = 2, className = " Art (23/24) " },
      new { classID = 1, className = "Art" }));
    var before = DateTime.UtcNow.AddSeconds(-1);

    var classes = await api.School.GetClassesAsync(TestContext.Current.CancellationToken);

    var filter = SchoolGetFilter(api, "/v2/Classes");
    var timestamp = filter.Split('\'')[1];
    var time = DateTime.ParseExact(timestamp, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture,
      DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
    Assert.InRange(time, before, DateTime.UtcNow);
    Assert.Equal($"startDate<='{timestamp}' and (endDate>='{timestamp}' or isnull(endDate,'')=''){{page:0}}", filter);
    Assert.Equal([(1, "Art"), (2, "Art"), (3, "Science")], classes.Select(row => (row.Id, row.Name)));
  }

  [Theory]
  [InlineData(null, " and startDate<'2024-03-01T00:00:00'")]
  [InlineData("2024-03-03", " and startDate<'2024-03-04T00:00:00'")]
  [InlineData("9999-12-31", "")]
  public async Task GetStaffAbsences_OverlappingRange_ReturnsOpenAbsencesWithValidStart(string? end, string upperBound)
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { staffAbsenceID = 9, startDate = "invalid" },
      new { staffAbsenceID = 3, employeeID = 19, startDate = "2024-02-28T09:00:00" },
      new { staffAbsenceID = 5, employeeID = 18, startDate = "2024-02-28T09:00:00", endDate = "2024-02-29T12:00:00" },
      new { staffAbsenceID = 4, employeeID = 18, startDate = "2024-02-28T09:00:00", staffAbsenceCodeDescription = " Training ", duration = 0.5m }));
    var endDate = end is null ? (DateOnly?)null : DateOnly.ParseExact(end, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    var absences = await api.School.GetStaffAbsencesAsync(LeapDay, endDate, TestContext.Current.CancellationToken);

    Assert.Equal("(endDate>='2024-02-29T00:00:00' or isnull(endDate,'')='')" + upperBound + "{page:0}",
      SchoolGetFilter(api, "/v2/StaffAbsences"));
    Assert.Equal([4, 5, 3], absences.Select(row => row.Id));
    Assert.Equal(new DateTime(2024, 2, 29, 12, 0, 0, DateTimeKind.Utc), absences[1].End);
    var absence = absences[0];
    Assert.Equal((4, 18, "Training", 0.5m), (absence.Id, absence.EmployeeId, absence.Type, absence.Duration));
    Assert.Equal(new DateTime(2024, 2, 28, 9, 0, 0, DateTimeKind.Utc), absence.Start);
    Assert.Null(absence.End);
  }

  [Fact]
  public async Task GetDetentions_SelectedStudents_ReturnsScheduledDetentionWithLinkedEvent()
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { detentionID = 10, studentID = 4, detentionStartDate = "2024-02-30T15:00:00" },
      new { detentionID = 9, studentID = 7, detentionStartDate = "2024-02-29T15:00:00" },
      new { detentionID = 12, studentID = 4, detentionStartDate = "2024-02-29T15:00:00" },
      new
      {
        detentionID = 11, studentID = 4, detentionStartDate = "2024-02-29T15:00:00", detentionEndDate = "2024-02-29T15:30:00",
        detentionTypeName = " Late ", isDetentionScheduled = "YES", isAuthorised = "No", isEscalated = "Yes",
        employeeID = 20, locationID = 32, eventRecordID = 47, periodDisplayName = " PM "
      }));

    var detentions = await api.School.GetDetentionsAsync(LeapDay, studentIds: [4, 7, 4], cancellationToken: TestContext.Current.CancellationToken);

    Assert.Equal("detentionStartDate>='2024-02-29T00:00:00' and detentionStartDate<'2024-03-01T00:00:00' and (studentID=4 or studentID=7){page:0}",
      SchoolGetFilter(api, "/v2/StudentDetentions"));
    Assert.Equal([11, 12, 9], detentions.Select(row => row.Id));
    var detention = detentions[0];
    Assert.Equal((11, 4, "Late", "PM"), (detention.Id, detention.StudentId, detention.Type, detention.PeriodName));
    Assert.Equal((20, 32, 47), (detention.EmployeeId, detention.LocationId, detention.EventRecordId));
    Assert.Equal(new DateTime(2024, 2, 29, 15, 30, 0, DateTimeKind.Utc), detention.End);
    Assert.True(detention.IsScheduled);
    Assert.False(detention.IsAuthorised);
    Assert.True(detention.IsEscalated);
  }

  [Theory]
  [InlineData(" Alternate ", "Alternate")]
  [InlineData(" ", "Original")]
  [InlineData(null, "Original")]
  public async Task GetExclusions_ReasonValues_ReturnsIdentifiedRowsWithPreferredReason(string? reason, string expectedReason)
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { studentExclusionID = 2 },
      new { studentExclusionID = 3, studentID = 8, exclusionStartDate = "2024-02-29" },
      new { studentID = 8 },
      new
      {
        studentExclusionID = 1, studentID = 8, exclusionStartDate = "2024-02-29", totalNumberOfExcludedDays = 1.5m,
        mainExclusionReason = " Original ", exclusionReason = reason, cancelled = true
      }));

    var exclusions = await api.School.GetExclusionsAsync(8, LeapDay, TestContext.Current.CancellationToken);

    Assert.Equal("studentID=8 and exclusionStartDate>='2024-02-29T00:00:00'{page:0}", SchoolGetFilter(api, "/v2/StudentExclusions"));
    Assert.Equal([1, 3], exclusions.Select(row => row.Id));
    Assert.False(exclusions[1].IsCancelled);
    var exclusion = exclusions[0];
    Assert.Equal((1, 8, expectedReason), (exclusion.Id, exclusion.StudentId, exclusion.Reason));
    Assert.Equal(LeapDay, exclusion.StartDate);
    Assert.Equal(1.5m, exclusion.Days);
    Assert.True(exclusion.IsCancelled);
  }

  [Theory]
  [InlineData("UNKNOWN")]
  [InlineData(" default ")]
  public async Task GetRoomCovers_PlaceholderRoom_ReturnsNullForPlaceholderAndMapsReplacement(string placeholder)
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { coverID = 1, coverDate = "invalid" },
      new { coverID = 3, coverDate = "2024-02-29", periodName = "P1" },
      new
      {
        coverID = 2, coverDate = "2024-02-29", periodName = " P2 ", coveredActivity = "Arts (23/24)",
        coveredRoomName = placeholder, coveringRoomName = " R2 ", coverReasonDescription = " Maintenance "
      }));

    var covers = await api.School.GetRoomCoversAsync(LeapDay, new DateOnly(2024, 3, 1), TestContext.Current.CancellationToken);

    Assert.Equal("coverDate>='2024-02-29T00:00:00' and coverDate<'2024-03-02T00:00:00'{page:0}", SchoolGetFilter(api, "/v2/RoomCovers"));
    Assert.Equal([3, 2], covers.Select(row => row.Id));
    var cover = covers[1];
    Assert.Equal((2, LeapDay, "P2", "Arts"), (cover.Id, cover.Date, cover.PeriodId, cover.ClassName));
    Assert.Equal("Maintenance", cover.Reason);
    Assert.Null(cover.CoveredRoom);
    Assert.Equal("R2", cover.CoveringRoom);
  }

  [Fact]
  public async Task GetStaffCovers_SameDateAndPeriod_ReturnsCoverAssignmentsInIdOrder()
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { coverID = 7, coverDate = "2024-02-29", periodName = "P2", coveredEmployeeID = 21 },
      new { coverID = 6, coverDate = "2024-02-29", periodName = " P2 ", coveredEmployeeID = 42, coveringEmployeeID = 24,
        coveredActivity = "Arts (23/24)", staffAbsenceType = " Training ", coverStatus = " Assigned " },
      new { coverID = 5, coverDate = "invalid" }));

    var covers = await api.School.GetStaffCoversAsync(LeapDay, cancellationToken: TestContext.Current.CancellationToken);

    Assert.Equal("coverDate>='2024-02-29T00:00:00' and coverDate<'2024-03-01T00:00:00'{page:0}", SchoolGetFilter(api, "/v2/StaffCovers"));
    Assert.Equal([6, 7], covers.Select(row => row.Id));
    var assigned = covers[0];
    Assert.Equal((LeapDay, "P2", "Arts", "Training", "Assigned"), (assigned.Date, assigned.PeriodId, assigned.ClassName, assigned.AbsenceType, assigned.CoverStatus));
    Assert.Equal(42, assigned.CoveredStaffId);
    Assert.Equal(24, assigned.CoveringStaffId);
    Assert.Null(covers[1].CoveringStaffId);
  }

  [Theory]
  [InlineData(null, "latestConsentStatus='Granted'")]
  [InlineData("Parent's photo", "latestConsentStatus='Granted' and parentalConsentTypeName='Parent''s photo'")]
  public async Task GetParentalConsent_OptionalConsentType_FiltersGrantedStatusAndSortsByStudent(string? type, string expectedFilter)
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { studentID = 7, parentalConsentTypeName = " Parent's photo " },
      new { studentID = 4, parentalConsentTypeName = "Parent's photo" }));

    var consents = await api.School.GetParentalConsentAsync(type, [7, 4, 7], TestContext.Current.CancellationToken);

    Assert.Equal(expectedFilter + " and (studentID=7 or studentID=4){page:0}", SchoolGetFilter(api, "/v2/StudentParentalConsent"));
    Assert.Equal([(4, "Parent's photo"), (7, "Parent's photo")], consents.Select(row => (row.StudentId, row.ConsentType)));
  }

  private static string SchoolGetFilter(TestApi api, string path)
  {
    var request = Assert.Single(api.Requests);
    Assert.Equal(HttpMethod.Get, request.Method);
    Assert.Equal(path, request.Path);
    Assert.Equal(TestApi.SchoolId.ToString(CultureInfo.InvariantCulture), request.Query("schoolId"));
    return request.EntityFilter;
  }
}
