using System.Globalization;

namespace BromcomEssentials.Tests.Integration.People;

[Trait("Category", "Integration")]
[Trait("Feature", "People")]
[Trait("Infrastructure", "InProcess")]
public class CommunicationLogTests
{
  [Theory]
  [InlineData(" INBOUND ", CommunicationLogDirection.Inbound)]
  [InlineData("outbound", CommunicationLogDirection.Outbound)]
  [InlineData("unrecognised", null)]
  [InlineData(null, null)]
  public async Task GetStudentCommunicationLogsAsync_DirectionValue_MapsRecognisedDirections(string? value, CommunicationLogDirection? expected)
  {
    using var api = new TestApi(_ => TestApi.Rows(new { studentID = 7, employeeID = 17, contactedBy = " J Doe ",
      contactedOn = "2024-02-29T15:45:12Z", direction = value, reason = " Update ", notes = " " }));

    var logs = await api.School.GetStudentCommunicationLogsAsync(7, new DateOnly(2024, 2, 29), expected,
      TestContext.Current.CancellationToken);

    var log = Assert.Single(logs);
    Assert.Equal(expected, log.Direction);
    Assert.Equal(7, log.StudentId);
    Assert.Equal(17, log.StaffId);
    Assert.Equal("J Doe", log.StaffName);
    Assert.Equal("Update", log.Message);
    Assert.Null(log.Notes);
    Assert.Equal(new DateTime(2024, 2, 29, 15, 45, 12, DateTimeKind.Utc), log.Timestamp);
    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/StudentCommunicationLogs", request.Path);
    var filter = "studentID=7 and contactedOn>='2024-02-29T00:00:00'";
    if (expected.HasValue) filter += $" and direction='{expected}'";
    Assert.Equal(filter + "{page:0}", request.EntityFilter);
  }

  [Fact]
  public async Task GetStudentCommunicationLogsAsync_NoFilters_OrdersByStudentThenTime()
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { studentID = 8, contactedOn = "2024-02-29T08:00:00", contactID = 1 },
      new { studentID = 7, contactedOn = "2024-02-29T10:00:00", contactID = 2 },
      new { studentID = 7, contactedOn = "2024-02-29T09:00:00", contactID = 3 }));

    var logs = await api.Client.GetStudentCommunicationLogsAsync(TestApi.SchoolId, cancellationToken: TestContext.Current.CancellationToken);

    Assert.Equal([3, 2, 1], logs.Select(log => log.ContactId));
    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/StudentCommunicationLogs", request.Path);
    Assert.Equal("{page:0}", request.EntityFilter);
  }

  public static MatrixTheoryData<bool, (string Wire, string Utc)> Timestamps => new([false, true],
  [
    ("2024-02-29T17:45:12+02:00", "2024-02-29T15:45:12Z"),
    ("2024-02-29T15:45:12.375Z", "2024-02-29T15:45:12.375Z"),
    ("2024-02-29T15:45:12", "2024-02-29T15:45:12Z")
  ]);

  [Theory]
  [MemberData(nameof(Timestamps))]
  public async Task GetStudentCommunicationLogsAsync_IsoTimestamp_PreservesUtcInstant(bool schoolBound, (string Wire, string Utc) timestamp)
  {
    using var api = new TestApi(_ => TestApi.Rows(new { studentID = 7, contactedOn = timestamp.Wire }));
    var token = TestContext.Current.CancellationToken;

    var logs = schoolBound
      ? await api.School.GetStudentCommunicationLogsAsync(cancellationToken: token)
      : await api.Client.GetStudentCommunicationLogsAsync(TestApi.SchoolId, cancellationToken: token);

    api.AssertGets("/v2/StudentCommunicationLogs");
    var expected = DateTimeOffset.Parse(timestamp.Utc, CultureInfo.InvariantCulture).UtcDateTime;
    var log = Assert.Single(logs);
    Assert.Equal(expected, log.Timestamp);
    Assert.Equal(DateTimeKind.Utc, log.Timestamp?.Kind);
  }
}
