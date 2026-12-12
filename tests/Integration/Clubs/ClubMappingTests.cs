namespace BromcomEssentials.Tests.Integration.Clubs;

[Trait("Category", "Integration")]
[Trait("Feature", "Clubs")]
[Trait("Infrastructure", "InProcess")]
public class ClubMappingTests
{
  [Fact]
  public async Task GetClubs_ClubDetails_MapsFieldsAndOrdersByNameThenId()
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { collectionId = 10, clubName = "Rowing", clubStartDate = "2024-02-29" },
      new { collectionId = 8, clubName = "Chess", clubStartDate = "2024-02-29" },
      new
      {
        collectionId = 5, clubName = " Chess ", clubDescription = " Weekly games ", clubTime = " 12:30 ",
        clubStartDate = "2024-02-29T12:30:00", clubEndDate = "2024-03-28", dayOfWeek = "thURsday", clubLength = "45",
        reservedSpaces = 2, membershipLimit = 14, whenLiveOnMcas = "2024-02-01T07:30:00Z",
        liveOnMcasEndDate = "2024-02-28T16:15:00Z", clubStaffFullName = " Sam Example ", clubRoom = " Room A ",
        associatedGroupName = "Year 8, , Year 9,", isWaitingListEnabledBoolen = true, isTripBoolen = true
      }));

    var clubs = await api.Client.GetClubsAsync(TestApi.SchoolId, new DateOnly(2024, 2, 29), new DateOnly(2024, 2, 29),
      TestContext.Current.CancellationToken);

    api.AssertGets("/v2/ClubDetails");
    Assert.Equal([5, 8, 10], [.. clubs.Select(club => club.Id)]);
    var club = clubs[0];
    Assert.Equal("Chess", club.Name);
    Assert.Equal("Weekly games", club.Description);
    Assert.Equal("12:30", club.Time);
    Assert.Equal(new DateOnly(2024, 2, 29), club.StartDate);
    Assert.Equal(new DateOnly(2024, 3, 28), club.EndDate);
    Assert.Equal(DayOfWeek.Thursday, club.DayOfWeek);
    Assert.Equal(45, club.Length);
    Assert.Equal(2, club.ReservedSpaces);
    Assert.Equal(14, club.MembershipLimit);
    Assert.Equal(new DateTime(2024, 2, 1, 7, 30, 0, DateTimeKind.Utc), club.McasLiveFrom);
    Assert.Equal(new DateTime(2024, 2, 28, 16, 15, 0, DateTimeKind.Utc), club.McasLiveUntil);
    Assert.Equal("Sam Example", club.StaffName);
    Assert.Equal("Room A", club.Room);
    Assert.Equal(["Year 8", "Year 9"], club.AssociatedGroups);
    Assert.True(club.IsWaitingListEnabled);
    Assert.True(club.IsTrip);
  }

  [Theory]
  [InlineData(" UNKNOWN ")]
  [InlineData("Default")]
  [InlineData(" ")]
  [InlineData(null)]
  public async Task GetClubs_MissingOrPlaceholderRoom_LeavesRoomUnset(string? room)
  {
    using var api = new TestApi(_ => TestApi.Rows(new { collectionId = 1, clubStartDate = "2024-02-29", clubRoom = room }));

    var clubs = await api.School.GetClubsAsync(new DateOnly(2024, 2, 29), new DateOnly(2024, 2, 29), TestContext.Current.CancellationToken);

    api.AssertGets("/v2/ClubDetails");
    Assert.Null(Assert.Single(clubs).Room);
  }

  [Theory]
  [InlineData(null)]
  [InlineData("2023-02-29")]
  [InlineData("bad")]
  public async Task GetClubs_InvalidStartDate_OmitsClub(string? startDate)
  {
    using var api = new TestApi(_ => TestApi.Rows(new { collectionId = 1, clubStartDate = startDate }));

    var clubs = await api.School.GetClubsAsync(new DateOnly(2024, 2, 29), new DateOnly(2024, 2, 29), TestContext.Current.CancellationToken);

    api.AssertGets("/v2/ClubDetails");
    Assert.Empty(clubs);
  }

  [Fact]
  public async Task GetClubAttendances_MembersAndMarks_MapsAndOrdersByClubStudentAndDate()
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { studentId = 2, clubId = 8, studentClubMembershipStartDate = "2024-01-02" },
      new { studentId = 5, clubId = 3, studentClubMembershipStartDate = "2024-01-02", attendanceDate = "2024-02-29" },
      new { studentId = 7, clubId = 3, studentClubMembershipStartDate = "2024-01-02" },
      new { studentId = 5, clubId = 3, studentClubMembershipStartDate = "2024-01-02", studentClubMembershipEndDate = "2024-03-07",
        mark = " P ", attendanceDate = "2024-02-28T12:30:00" }));

    var records = await api.School.GetClubAttendancesAsync(new DateOnly(2024, 2, 28), new DateOnly(2024, 2, 29),
      cancellationToken: TestContext.Current.CancellationToken);

    api.AssertGets("/v2/ClubStudentsAndAttendance");
    Assert.Equal<(int, int, int?)>([(3, 5, 28), (3, 5, 29), (3, 7, null), (8, 2, null)],
      records.Select(row => (row.ClubId, row.StudentId, row.AttendanceDate?.Day)));
    Assert.Equal(new DateOnly(2024, 1, 2), records[0].MembershipStartDate);
    Assert.Equal(new DateOnly(2024, 3, 7), records[0].MembershipEndDate);
    Assert.Equal(new DateOnly(2024, 2, 28), records[0].AttendanceDate);
    Assert.Equal("P", records[0].Mark);
    Assert.Null(records[1].MembershipEndDate);
    Assert.Null(records[1].Mark);
  }

  [Theory]
  [InlineData(null)]
  [InlineData("invalid date")]
  public async Task GetClubAttendances_InvalidMembershipStart_OmitsAttendance(string? startDate)
  {
    using var api = new TestApi(_ => TestApi.Rows(new { studentId = 5, clubId = 3, studentClubMembershipStartDate = startDate }));

    var records = await api.School.GetClubAttendancesAsync(new DateOnly(2024, 2, 29), cancellationToken: TestContext.Current.CancellationToken);

    api.AssertGets("/v2/ClubStudentsAndAttendance");
    Assert.Empty(records);
  }
}
