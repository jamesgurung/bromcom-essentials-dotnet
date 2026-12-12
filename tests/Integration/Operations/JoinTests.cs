namespace BromcomEssentials.Tests.Integration.Operations;

[Trait("Category", "Integration")]
[Trait("Infrastructure", "InProcess")]
[Trait("Feature", "Operations")]
public class JoinTests
{
  [Theory]
  [InlineData(false, false)]
  [InlineData(true, false)]
  [InlineData(false, true)]
  [InlineData(true, true)]
  public async Task GetBehaviourEvents_OptionalRelatedRecords_JoinsOnlyRequestedDetails(bool classifications, bool outcomes)
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/BehaviourEventRecords" => TestApi.Rows(
        new { eventRecordID = 12, studentID = 9, eventDate = "2024-02-29T14:00:00" },
        new { eventRecordID = 10, studentID = 8, eventID = 7, ownerID = 4, eventDate = "2024-02-29T10:12:30",
          adjustment = -2, processed = true, reviewedBy = " Reviewer " }),
      "/v2/BehaviourEventRecordClassifications" => TestApi.Rows(
        new { eventRecordID = 10, classificationDescription = " Cooperation " },
        new { eventRecordID = 12, classificationDescription = " " },
        new { eventRecordID = 11, classificationDescription = "Unrelated" }),
      "/v2/EventRecordOutcomes" => TestApi.Rows(new { eventRecordID = 10, outcomeDescription = " Letter " }),
      _ => throw new InvalidOperationException(request.Path)
    });
    var events = await api.School.GetBehaviourEventsAsync(new(2024, 2, 29), includeClassifications: classifications,
      includeOutcomes: outcomes, cancellationToken: TestContext.Current.CancellationToken);

    var expectedPaths = new List<string> { "/v2/BehaviourEventRecords" };
    if (classifications) expectedPaths.Add("/v2/BehaviourEventRecordClassifications");
    if (outcomes) expectedPaths.Add("/v2/EventRecordOutcomes");
    api.AssertGets([.. expectedPaths]);
    Assert.Equal([10, 12], events.Select(ev => ev.Id));
    var first = events[0];
    Assert.Equal(8, first.StudentId);
    Assert.Equal(7, first.EventTypeId);
    Assert.Equal(4, first.StaffId);
    Assert.Equal(-2, first.Points);
    Assert.True(first.IsProcessed);
    Assert.Equal("Reviewer", first.ReviewedBy);
    Assert.Equal(new DateTime(2024, 2, 29, 10, 12, 30, DateTimeKind.Utc), first.Date);
    if (classifications)
    {
      Assert.Equal(["Cooperation"], first.Classifications);
      Assert.Empty(events[1].Classifications!);
    }
    else
    {
      Assert.All(events, ev => Assert.Null(ev.Classifications));
    }

    if (outcomes)
    {
      Assert.Equal(["Letter"], first.Outcomes);
      Assert.Empty(events[1].Outcomes!);
    }
    else
    {
      Assert.All(events, ev => Assert.Null(ev.Outcomes));
    }

    Assert.All(api.Requests, request => Assert.Equal("173", request.Query("schoolId")));
    var primary = Assert.Single(api.Requests, request => request.Path == "/v2/BehaviourEventRecords");
    Assert.Equal("eventDate>='2024-02-29T00:00:00' and eventDate<'2024-03-01T00:00:00'{page:0}", primary.EntityFilter);
    var related = api.Requests.Where(request => request.Path != primary.Path).ToList();
    Assert.Equal((classifications ? 1 : 0) + (outcomes ? 1 : 0), related.Count);
    Assert.All(related, request => Assert.Equal("eventRecordID>=10 and eventRecordID<=12{page:0}", request.EntityFilter));
  }

  [Fact]
  public async Task GetBehaviourEvents_FilteredRecords_BatchesRelatedRequestsByDistinctEventId()
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/BehaviourEventRecords" => TestApi.Rows([.. Enumerable.Range(1, 51).Select(id => new { eventRecordID = id * 2, studentID = 8, eventDate = "2024-02-29T09:00:00" })]),
      "/v2/EventRecordOutcomes" => TestApi.Rows(),
      _ => throw new InvalidOperationException(request.Path)
    });
    var result = await api.Client.GetBehaviourEventsAsync(98, new(2024, 2, 29), studentIds: [8, 8],
      eventTypeIds: [7, 2, 7], isProcessed: false, includeOutcomes: true, cancellationToken: TestContext.Current.CancellationToken);

    api.AssertGets("/v2/BehaviourEventRecords", "/v2/EventRecordOutcomes", "/v2/EventRecordOutcomes");
    Assert.Equal(51, result.Count);
    Assert.All(api.Requests, request => Assert.Equal("98", request.Query("schoolId")));
    var events = Assert.Single(api.Requests, request => request.Path == "/v2/BehaviourEventRecords");
    Assert.Equal("eventDate>='2024-02-29T00:00:00' and eventDate<'2024-03-01T00:00:00'" +
      " and (studentID=8) and (eventID=7 or eventID=2) and processed='False'{page:0}", events.EntityFilter);
    var batches = api.Requests.Where(request => request.Path == "/v2/EventRecordOutcomes").Select(r => r.EntityFilter).ToArray();
    Assert.Equal(2, batches.Length);
    var firstBatch = string.Join(" or ", Enumerable.Range(1, 50).Select(id => FormattableString.Invariant($"eventRecordID={id * 2}")));
    Assert.Contains($"({firstBatch}){{page:0}}", batches);
    Assert.Contains("(eventRecordID=102){page:0}", batches);
  }

  [Theory]
  [InlineData(7, null, "(eventID=7)")]
  [InlineData(null, true, "processed='True'")]
  public async Task GetBehaviourEvents_NonStudentFilter_RequestsOnlyMatchingEventIds(int? eventType, bool? processed, string filter)
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/BehaviourEventRecords" => TestApi.Rows(
        new { eventRecordID = 10, eventDate = "2024-02-29T09:00:00" },
        new { eventRecordID = 12, eventDate = "2024-02-29T10:00:00" }),
      "/v2/EventRecordOutcomes" => TestApi.Rows(new { eventRecordID = 12, outcomeDescription = "Letter" }),
      _ => throw new InvalidOperationException(request.Path)
    });

    var events = await api.School.GetBehaviourEventsAsync(new(2024, 2, 29), eventTypeIds: eventType is int id ? [id] : null,
      isProcessed: processed, includeOutcomes: true, cancellationToken: TestContext.Current.CancellationToken);

    api.AssertGets("/v2/BehaviourEventRecords", "/v2/EventRecordOutcomes");
    Assert.Equal(["Letter"], Assert.Single(events, row => row.Id == 12).Outcomes);
    var records = Assert.Single(api.Requests, request => request.Path == "/v2/BehaviourEventRecords");
    Assert.EndsWith($" and {filter}{{page:0}}", records.EntityFilter);
    var outcomes = Assert.Single(api.Requests, request => request.Path == "/v2/EventRecordOutcomes");
    Assert.Equal("(eventRecordID=10 or eventRecordID=12){page:0}", outcomes.EntityFilter);
  }

  [Fact]
  public async Task GetDepartments_MixedMembership_JoinsDistinctSubjectsAndStaffByDepartment()
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/Departments" => TestApi.Rows(
        new { departmentID = 2, collectionName = " Physics ", subjectID = 4 },
        new { departmentID = 2, collectionName = " Physics ", subjectID = 4 },
        new { departmentID = 2, collectionName = " Physics ", subjectID = 99 },
        new { departmentID = 1, collectionName = "Art" }),
      "/v2/Subjects" => TestApi.Rows(new { subjectID = 4, subjectName = " Mechanics ", abbreviation = " ME " }),
      "/v2/DepartmentTeachers" => TestApi.Rows(
        new { departmentID = 2, personID = 27, collectionRoleTypeDescription = " head OF department " },
        new { departmentID = 2, personID = 28, collectionRoleTypeDescription = "Deputy HoD" },
        new { departmentID = 2, personID = 29, collectionRoleTypeDescription = "Teacher" },
        new { departmentID = 2, personID = 29, collectionRoleTypeDescription = "Teacher" },
        new { departmentID = 3, personID = 30, collectionRoleTypeDescription = "Teacher" }),
      _ => throw new InvalidOperationException(request.Path)
    });
    var departments = await api.School.GetDepartmentsAsync(TestContext.Current.CancellationToken);

    Assert.All(api.Requests, request => Assert.Equal("173", request.Query("schoolId")));
    api.AssertGets("/v2/Departments", "/v2/Subjects", "/v2/DepartmentTeachers");
    Assert.Equal(["Art", "Physics"], departments.Select(d => d.Name));
    Assert.Empty(departments[0].Subjects);
    Assert.Empty(departments[0].TeacherIds);
    Assert.Null(departments[0].HeadOfDepartmentId);
    var physics = departments[1];
    var subject = Assert.Single(physics.Subjects);
    Assert.Equal((4, "Mechanics", "ME"), (subject.Id, subject.Name, subject.Code));
    Assert.Equal(27, physics.HeadOfDepartmentId);
    Assert.Equal([27, 28], physics.LeaderIds.Order());
    Assert.Equal([27, 28, 29], physics.TeacherIds.Order());
  }
}
