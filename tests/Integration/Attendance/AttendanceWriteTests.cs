using System.Globalization;
using System.Text.Json;

namespace BromcomEssentials.Tests.Integration.Attendance;

[Trait("Category", "Integration")]
[Trait("Infrastructure", "InProcess")]
[Trait("Feature", "Attendance")]
public class AttendanceWriteTests
{
  [Theory]
  [InlineData("L", 12, "Traffic delay")]
  [InlineData(null, 0, null)]
  public async Task SetAttendance_SchoolBoundMark_PostsSchoolDetailsAndCurrentUtcTimestamp(string? mark, int minutesLate, string? comment)
  {
    using var api = new TestApi();
    var before = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    await api.School.SetAttendanceAsync(314, 159, mark, minutesLate, comment, 271, TestContext.Current.CancellationToken);
    var after = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    var request = Assert.Single(api.Requests);
    Assert.Equal(HttpMethod.Post, request.Method);
    Assert.Equal("/v2/Attendances", request.Path);
    Assert.NotNull(request.Body);
    using var body = JsonDocument.Parse(request.Body);
    var payload = body.RootElement;
    Assert.Equal(TestApi.SchoolId, payload.GetProperty("schoolId").GetInt32());
    Assert.Equal(314, payload.GetProperty("studentId").GetInt32());
    Assert.Equal(159, payload.GetProperty("calendarId").GetInt32());
    Assert.Equal(mark, payload.GetProperty("attendanceMark").GetString());
    Assert.Equal(minutesLate, payload.GetProperty("minutesLate").GetInt32());
    Assert.Equal(comment, payload.GetProperty("attendanceComment").GetString());
    Assert.Equal(271, payload.GetProperty("attendanceTakenBy").GetInt32());
    Assert.Equal("", payload.GetProperty("natureOfActivity").GetString());
    var timestamp = DateTimeOffset.ParseExact(payload.GetProperty("attendanceTakenDateTime").GetString()!,
      "yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);
    Assert.InRange(timestamp.ToUnixTimeMilliseconds(), before, after);
  }
}
