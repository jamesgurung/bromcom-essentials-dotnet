using System.Globalization;
using System.Text.Json;

namespace BromcomEssentials.Tests.Integration.Operations;

[Trait("Category", "Integration")]
[Trait("Infrastructure", "InProcess")]
[Trait("Feature", "Operations")]
public class WriteTests
{
  [Theory]
  [InlineData(null, null, null)]
  [InlineData(101, 27, 31)]
  public async Task SetBehaviourEvent_CreateOrUpdate_PostsEventForBoundSchool(int? id, int? classId, int? locationId)
  {
    using var api = new TestApi();
    await api.School.SetBehaviourEventAsync(new BehaviourEventRequest
    {
      Id = id, StudentId = 73, EventTypeId = 11, StaffId = 19, ClassId = classId, LocationId = locationId,
      Date = new DateTime(2024, 2, 29, 9, 10, 11, 123, DateTimeKind.Utc),
      Points = -2, Comment = "External note", InternalComment = "Internal note"
    }, TestContext.Current.CancellationToken);

    var request = Assert.Single(api.Requests);
    Assert.Equal(HttpMethod.Post, request.Method);
    Assert.Equal("/v2/BehaviourEventRecords", request.Path);
    var expected = JsonSerializer.SerializeToElement(new
    {
      schoolId = TestApi.SchoolId, eventRecordId = id ?? 0, studentId = 73, eventId = 11, ownerId = 19,
      classId = classId ?? 0, locationId = locationId ?? 0, eventDate = "2024-02-29T09:10:11.123Z",
      adjustment = -2, comment = "External note", internalComment = "Internal note"
    });
    using var body = JsonDocument.Parse(request.Body!);
    Assert.Equal(expected, body.RootElement, JsonElement.DeepEquals);
  }

  [Theory]
  [InlineData(DateTimeKind.Local)]
  [InlineData(DateTimeKind.Unspecified)]
  public async Task SetBehaviourEvent_NonUtcDate_SendsUtcTimestamp(DateTimeKind kind)
  {
    using var api = new TestApi();
    var date = new DateTime(2024, 7, 1, 9, 10, 11, 123, kind);
    await api.Client.SetBehaviourEventAsync(27, new BehaviourEventRequest
    {
      StudentId = 73, EventTypeId = 11, StaffId = 19, Date = date
    }, TestContext.Current.CancellationToken);

    var request = Assert.Single(api.Requests);
    Assert.Equal(HttpMethod.Post, request.Method);
    Assert.Equal("/v2/BehaviourEventRecords", request.Path);
    using var body = JsonDocument.Parse(request.Body!);
    var utc = kind == DateTimeKind.Local ? date.ToUniversalTime() : DateTime.SpecifyKind(date, DateTimeKind.Utc);
    Assert.Equal(utc.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture),
      body.RootElement.GetProperty("eventDate").GetString());
  }

  [Fact]
  public async Task SetBehaviourEvent_OnlyRequiredFields_PostsDefaultsAndCurrentUtcDate()
  {
    using var api = new TestApi();
    var before = DateTime.UtcNow;
    await api.School.SetBehaviourEventAsync(new BehaviourEventRequest
    {
      StudentId = 73, EventTypeId = 11, StaffId = 19
    }, TestContext.Current.CancellationToken);
    var after = DateTime.UtcNow;

    var request = Assert.Single(api.Requests);
    Assert.Equal(HttpMethod.Post, request.Method);
    Assert.Equal("/v2/BehaviourEventRecords", request.Path);
    using var body = JsonDocument.Parse(request.Body!);
    var json = body.RootElement;
    Assert.Equal(0, json.GetProperty("adjustment").GetInt32());
    Assert.Null(json.GetProperty("comment").GetString());
    Assert.Null(json.GetProperty("internalComment").GetString());
    AssertUtcInstant(json.GetProperty("eventDate").GetString(), before, after);
  }

  [Theory]
  [InlineData(null)]
  [InlineData(201)]
  public async Task SetResult_CreateOrUpdate_PostsAssessmentWithUtcDates(int? id)
  {
    using var api = new TestApi();
    var before = DateTime.UtcNow;
    await api.School.SetResultAsync(new AssessmentResultRequest
    {
      Id = id, StudentId = 73, AssessmentTypeId = 2, TermId = 3, YearGroupId = 4,
      SubjectId = 5, ModifiedBy = 19, Result = "A*"
    }, TestContext.Current.CancellationToken);
    var after = DateTime.UtcNow;

    var request = Assert.Single(api.Requests);
    Assert.Equal(HttpMethod.Post, request.Method);
    Assert.Equal("/v2/AssessmentResults", request.Path);
    using var body = JsonDocument.Parse(request.Body!);
    var json = body.RootElement;
    Assert.Equal(TestApi.SchoolId, json.GetProperty("schoolId").GetInt32());
    Assert.Equal(id.HasValue, json.TryGetProperty("studentResultID", out var resultId));
    if (id.HasValue) Assert.Equal(id.Value, resultId.GetInt32());
    Assert.Equal(73, json.GetProperty("studentID").GetInt32());
    Assert.Equal(2, json.GetProperty("assessmentTypeID").GetInt32());
    Assert.Equal(3, json.GetProperty("termID").GetInt32());
    Assert.Equal(4, json.GetProperty("yearGroupID").GetInt32());
    Assert.Equal(5, json.GetProperty("subjectID").GetInt32());
    Assert.Equal(19, json.GetProperty("modifiedBy").GetInt32());
    Assert.Equal("A*", json.GetProperty("result").GetString());
    Assert.Equal("", json.GetProperty("notes").GetString());
    Assert.Equal("", json.GetProperty("foreColour").GetString());
    Assert.Equal("", json.GetProperty("backgroundColour").GetString());
    Assert.False(json.GetProperty("isProtected").GetBoolean());
    var timestamp = json.GetProperty("resultDate").GetString();
    Assert.Equal(timestamp, json.GetProperty("modifiedDate").GetString());
    AssertUtcInstant(timestamp, before, after);
  }

  private static void AssertUtcInstant(string? timestamp, DateTime before, DateTime after)
  {
    var instant = DateTime.ParseExact(timestamp!, "yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture,
      DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
    Assert.InRange(instant, before.AddTicks(-(before.Ticks % TimeSpan.TicksPerMillisecond)), after);
  }
}
