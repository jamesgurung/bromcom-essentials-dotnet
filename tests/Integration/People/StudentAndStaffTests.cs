namespace BromcomEssentials.Tests.Integration.People;

[Trait("Category", "Integration")]
[Trait("Feature", "People")]
[Trait("Infrastructure", "InProcess")]
public class StudentAndStaffTests
{
  [Theory]
  [InlineData(true)]
  [InlineData(false)]
  public async Task GetStudentsAsync_NoStudentsInRollWindow_SendsInclusiveFilterAndStops(bool todayOnly)
  {
    using var api = new TestApi();
    var before = DateOnly.FromDateTime(DateTime.UtcNow);
    var since = new DateOnly(2024, 2, 29);
    var token = TestContext.Current.CancellationToken;

    var students = todayOnly ? await api.School.GetStudentsAsync(token) : await api.School.GetStudentsAsync(since, token);

    var after = DateOnly.FromDateTime(DateTime.UtcNow);
    Assert.Empty(students);
    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/StudentFlatView", request.Path);
    var possibleFilters = new[] { before, after }.Select(today => FormattableString.Invariant(
      $"dateOfEntry<'{today.AddDays(1):yyyy-MM-dd}' and (dateOfLeaving>='{(todayOnly ? today : since):yyyy-MM-dd}' or isnull(dateOfLeaving,'')=''){{page:0}}"));
    Assert.Contains(request.EntityFilter, possibleFilters);
  }

  [Fact]
  public async Task GetStudentsAsync_NoMatchingContacts_MapsEnrolmentsWithoutPersonLookups()
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/StudentFlatView" => TestApi.Rows(
        new { studentID = 11, enrolmentStateName = "C", tutorGroupName = " 8B " },
        new { studentID = 12, enrolmentStateName = "M", dualRegisteredWith = " North " },
        new { studentID = 13, enrolmentStateName = "S" },
        new { studentID = 14, enrolmentStateName = "G" },
        new { studentID = 16, enrolmentStateName = "?" }),
      "/v2/StudentContacts" => TestApi.Rows(new { studentID = 15, contactID = 23 }),
      "/v2/StudentImportedCtfAssessments" or "/v2/YearGroupSubjectStudents" => TestApi.Rows(),
      "/v2/StudentTimetables" => TestApi.Rows(
        new { studentID = 11, weekNumber = "1", timetableDay = 2, periodName = "1", classStaffRoom = " 8B \n \nLab" },
        new { studentID = 11, weekNumber = "1", timetableDay = 2, periodName = "2", classStaffRoom = " " }),
      _ => throw new InvalidOperationException(request.Path)
    });

    var students = await api.Client.GetStudentsAsync(TestApi.SchoolId, TestContext.Current.CancellationToken);

    api.AssertGets(["/v2/StudentFlatView", "/v2/StudentContacts", "/v2/StudentImportedCtfAssessments", "/v2/YearGroupSubjectStudents",
      .. Enumerable.Repeat("/v2/StudentTimetables", 6)]);
    var byId = students.ToDictionary(student => student.Id);
    Assert.Equal("Single Registration", byId[11].EnrolmentStatus);
    Assert.Equal("8B", byId[11].TutorGroup);
    var lesson = Assert.Single(byId[11].Timetable);
    Assert.Equal("8B", lesson.Class);
    Assert.Null(lesson.TeacherCode);
    Assert.Equal("Main - Dual Registration", byId[12].EnrolmentStatus);
    Assert.Equal("North", byId[12].DualRegisteredWith);
    Assert.Equal("Subsidiary - Dual Registration", byId[13].EnrolmentStatus);
    Assert.Equal("Guest", byId[14].EnrolmentStatus);
    Assert.Null(byId[16].EnrolmentStatus);
    Assert.All(students, student => Assert.Empty(student.Contacts));
  }

  [Fact]
  public async Task GetStudentsAsync_RelatedAndUnrelatedRows_JoinsOnlyMatchingStudentData()
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/StudentFlatView" => TestApi.Rows(
        new { studentID = 23, lastName = " Zed ", dateOfLeaving = "2024-07-19T00:00:00+01:00" },
        new { studentID = 17, firstName = "Alice", preferredFirstName = " Ali ", lastName = " Abe ",
          dateOfBirth = "2011-12-31", dateOfEntry = "2021-09-01T00:00:00+01:00", yearGroup = "09",
          tutorGroupName = " NoTutorGrp ", everFsm6Flag = "YeS", studentEmail = " ALI@EXAMPLE.INVALID " },
        new { studentID = 17, lastName = "duplicate" }),
      "/v2/StudentContacts" => TestApi.Rows(
        new { studentID = 17, contactID = 46, contactPriority = 3 },
        new { studentID = 17, contactID = 45, contactPriority = 2 },
        new { studentID = 18, contactID = 43, contactPriority = 1 },
        new { studentID = 17, contactID = 42, contactPriority = 1, parentResponsibility = true,
          contactRelationType = " Guardian ", contactPriorityTelephoneNumber = "+1 (555) 0101" }),
      "/v2/People" => TestApi.Rows(
        new { personID = 42, firstName = "Alex", preferredFirstName = " Al ", lastName = " Avery ", isDiscloseAddress = true },
        new { personID = 45, firstName = " Jo ", lastName = "Jones", preferredLastName = " Lee " }),
      "/v2/PersonCommunications" => TestApi.Rows(
        new { personID = 42, mobileTelephone = "+15550101", homeTelephone = "555 0102", workTelephone = "unused", workEmail = " WORK@EXAMPLE.INVALID " },
        new { personID = 45, homeEmail = " HOME@EXAMPLE.INVALID ", workEmail = "other@example.invalid" }),
      "/v2/StudentImportedCtfAssessments" => TestApi.Rows(
        new { studentID = 17, component = "RSS", result = " 108 ", resultDate = "2022-07-01T00:00:00Z" },
        new { studentID = 17, component = "RSS", result = "101", resultDate = "2022-06-01T00:00:00Z" },
        new { studentID = 18, component = "MSS", result = "105" }),
      "/v2/YearGroupSubjectStudents" => TestApi.Rows(
        new { studentID = 17, className = " 9X (24/25) ", subjectDescription = " Art " },
        new { studentID = 17, className = "9x" }, new { studentID = 18, className = "unrelated" }),
      "/v2/StudentTimetables" => TestApi.Rows(
        new { studentID = 17, weekNumber = "1", timetableDay = 2, periodName = "3", periodStartDate = "2024-09-17",
          classStaffRoom = "9X (24/25)\nAB\nLab", locationName = " UNKNOWN " },
        new { studentID = 17, weekNumber = "1", timetableDay = 2, periodName = "3", periodStartDate = "2024-09-24",
          classStaffRoom = "Later class\nCD", locationName = "Later room" },
        new { studentID = 17, weekNumber = "1", timetableDay = 2, periodName = "4", classStaffRoom = " \nAB" },
        new { studentID = 17, weekNumber = "1", timetableDay = 2, periodName = "5", classStaffRoom = "Incomplete" },
        new { studentID = 17, weekNumber = "1", timetableDay = 2, periodName = "Break", className = "Break" },
        new { weekNumber = "1", timetableDay = 2, periodName = "6", className = "unassigned" },
        new { studentID = 18, weekNumber = "1", timetableDay = 2, periodName = "3", className = "unrelated" }),
      _ => throw new InvalidOperationException(request.Path)
    });

    var students = await api.School.GetStudentsAsync(new DateOnly(2020, 9, 1), TestContext.Current.CancellationToken);

    api.AssertGets(["/v2/StudentFlatView", "/v2/StudentContacts", "/v2/People", "/v2/PersonCommunications",
      "/v2/StudentImportedCtfAssessments", "/v2/YearGroupSubjectStudents", .. Enumerable.Repeat("/v2/StudentTimetables", 6)]);
    Assert.Equal([17, 23], students.Select(s => s.Id));
    var student = students[0];
    Assert.Equal("Ali", student.Forename);
    Assert.Equal("Abe", student.Surname);
    Assert.Equal("ali@example.invalid", student.Email);
    Assert.Equal(new DateOnly(2011, 12, 31), student.DateOfBirth);
    Assert.Equal(new DateOnly(2021, 9, 1), student.DateOfEntry);
    Assert.Equal(9, student.YearGroup);
    Assert.Null(student.TutorGroup);
    Assert.True(student.IsFsmEver6);
    Assert.Equal("108", student.KS2Reading);
    Assert.Null(student.KS2Maths);
    Assert.Equal([42, 45, 46], student.Contacts.Select(c => c.Id));
    var second = student.Contacts[1];
    Assert.Equal("Jo", second.Forename);
    Assert.Equal("Lee", second.Surname);
    Assert.Equal("home@example.invalid", second.Email);
    Assert.Null(student.Contacts[2].Email);
    var guardian = student.Contacts[0];
    Assert.Equal("Al", guardian.Forename);
    Assert.Equal("Avery", guardian.Surname);
    Assert.True(guardian.HasParentalResponsibility);
    Assert.True(guardian.IsAddressConfidential);
    Assert.Equal("Guardian", guardian.Relationship);
    Assert.Equal("work@example.invalid", guardian.Email);
    Assert.Equal(["+15550101", "5550102"], guardian.Telephones);
    var subject = Assert.Single(student.Classes);
    Assert.Equal("9X", subject.Name);
    Assert.Equal("Art", subject.Subject);
    var lesson = Assert.Single(student.Timetable);
    Assert.Equal("W01:D02:03", lesson.Period);
    Assert.Equal("9X", lesson.Class);
    Assert.Null(lesson.Room);
    Assert.Equal("AB", lesson.TeacherCode);
    Assert.Equal(new DateOnly(2024, 7, 19), students[1].DateOfLeaving);
    Assert.Empty(students[1].Contacts);
    Assert.Empty(students[1].Classes);
    Assert.Empty(students[1].Timetable);
    Assert.All(api.Requests, request => Assert.Equal("173", request.Query("schoolId")));
  }

  [Fact]
  public async Task GetStaffAsync_MultipleStaff_MatchesManagersAndTimetablesByEmployee()
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/Staff" => TestApi.Rows(new { staffID = 82, staffCode = "SZ", lastName = "Zed" },
        new { staffID = 81, staffCode = " AA ", firstName = "Ari", lastName = "Alf", workEmail = " ARI@EXAMPLE.INVALID " },
        new { staffID = 80, staffCode = " " }, new { staffID = 81, staffCode = "duplicate" }),
      "/v2/StaffLineManagers" => TestApi.Rows(new { employeeID = 81, lineManagerEmployeeID = 82 }),
      "/v2/Timetable" => TestApi.Rows(
        new { staffID = 81, weekNumber = "2", timetableDay = 4, periodName = "1", timetableEntry = "7B (24/25)",
          className = "7B (24/25)", locationName = " Lab ", periodStartDate = "2024-03-07" },
        new { weekNumber = "2", timetableDay = 4, periodName = "2", timetableEntry = "Unassigned" },
        new { staffID = 81, weekNumber = "2", periodName = "3", timetableEntry = "No day" },
        new { staffID = 81, weekNumber = "A", timetableDay = 4, periodName = "4", timetableEntry = "Bad week" },
        new { staffID = 81, weekNumber = "2", timetableDay = 4, periodName = "5", timetableEntry = " " },
        new { staffID = 81, weekNumber = "2", timetableDay = 4, periodName = "1", timetableEntry = "Later",
          className = "7b", periodStartDate = "2024-03-14" }),
      _ => throw new InvalidOperationException(request.Path)
    });

    var staff = await api.Client.GetStaffAsync(890, TestContext.Current.CancellationToken);

    AssertStaffRequests(api);
    Assert.Equal([81, 82], staff.Select(s => s.Id));
    Assert.Equal("AA", staff[0].StaffCode);
    Assert.Equal("ari@example.invalid", staff[0].Email);
    Assert.Equal(82, staff[0].LineManagerId);
    Assert.Equal("7B", Assert.Single(staff[0].Classes));
    var entry = Assert.Single(staff[0].Timetable);
    Assert.Equal("W02:D04:01", entry.Period);
    Assert.Equal("7B", entry.Class);
    Assert.Equal("Lab", entry.Room);
    Assert.Null(staff[1].LineManagerId);
    Assert.Empty(staff[1].Timetable);
    Assert.Empty(staff[1].Classes);
    Assert.All(api.Requests, request => Assert.Equal("890", request.Query("schoolId")));
  }

  [Theory]
  [InlineData(0, 6)]
  [InlineData(4, 6)]
  [InlineData(5, 2)]
  public async Task GetStaffAsync_RepeatingTimetableDays_ReadsWeeklyWindowsUntilCompleteOrLimit(int days, int expectedWindows)
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/Staff" => TestApi.Rows(new { staffID = 81, staffCode = "AA" }),
      "/v2/StaffLineManagers" => TestApi.Rows(),
      "/v2/Timetable" => TestApi.Rows([.. Enumerable.Range(1, days).Select(day =>
        new { staffID = 81, weekNumber = "1", timetableDay = day, periodName = "1", timetableEntry = "7B" })]),
      _ => throw new InvalidOperationException(request.Path)
    });
    var before = DateOnly.FromDateTime(DateTime.UtcNow);

    var staff = await api.School.GetStaffAsync(TestContext.Current.CancellationToken);

    var after = DateOnly.FromDateTime(DateTime.UtcNow);
    AssertStaffRequests(api, expectedWindows);
    Assert.Equal(days, Assert.Single(staff).Timetable.Count);
    var windows = api.Requests.Where(request => request.Path == "/v2/Timetable").ToList();
    Assert.Equal(expectedWindows, windows.Count);
    for (var week = 0; week < windows.Count; week++)
    {
      var possibleFilters = new[] { before, after }.Select(day => FormattableString.Invariant(
        $"periodStartDate>='{day.AddDays(7 * week):yyyy-MM-dd}' and periodStartDate<'{day.AddDays(7 * (week + 1)):yyyy-MM-dd}' and isCover=0{{page:0}}"));
      Assert.Contains(windows[week].EntityFilter, possibleFilters);
    }
    Assert.All(api.Requests, request => Assert.Equal("173", request.Query("schoolId")));
  }

  [Theory]
  [InlineData(false)]
  [InlineData(true)]
  public async Task GetStaffAsync_WholeNumberExtensionInDecimalNotation_ReturnsExtensionNumber(bool schoolBound)
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/Staff" => TestApi.Json("""{"success":true,"data":[{"staffID":81,"staffCode":"AA","extensionNo":301.0}]}"""),
      "/v2/StaffLineManagers" or "/v2/Timetable" => TestApi.Rows(),
      _ => throw new InvalidOperationException(request.Path)
    });
    var token = TestContext.Current.CancellationToken;

    var staff = schoolBound
      ? await api.School.GetStaffAsync(token)
      : await api.Client.GetStaffAsync(TestApi.SchoolId, token);

    AssertStaffRequests(api);
    Assert.Equal(301, Assert.Single(staff).TelephoneExtension);
  }

  [Theory]
  [InlineData(301.5)]
  [InlineData(2147483648.0)]
  public async Task GetStaffAsync_ExtensionNotRepresentableAsInteger_RejectsResponse(double extensionNo)
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/Staff" => TestApi.Rows(new { staffID = 81, staffCode = "AA", extensionNo }),
      "/v2/StaffLineManagers" or "/v2/Timetable" => TestApi.Rows(),
      _ => throw new InvalidOperationException(request.Path)
    });

    var error = await Assert.ThrowsAsync<InvalidOperationException>(() => api.School.GetStaffAsync(TestContext.Current.CancellationToken));

    Assert.Contains("Invalid telephone extension", error.Message, StringComparison.Ordinal);
    AssertStaffRequests(api);
  }

  private static void AssertStaffRequests(TestApi api, int windows = 6) =>
    api.AssertGets(["/v2/Staff", "/v2/StaffLineManagers", .. Enumerable.Repeat("/v2/Timetable", windows)]);
}
