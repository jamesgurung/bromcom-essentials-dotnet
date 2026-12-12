namespace BromcomEssentials.Tests.Unit.Clubs;

[Trait("Category", "Unit")]
[Trait("Feature", "Clubs")]
public class ClubValidationTests
{
  [Theory]
  [InlineData(nameof(BromcomClient.GetClubsAsync))]
  [InlineData(nameof(BromcomClient.GetClubAttendancesAsync))]
  public async Task GetClubData_ReversedDateRange_RejectsEndDateBeforeSending(string action)
  {
    using var api = new TestApi();
    var start = new DateOnly(2024, 3, 1);
    var end = new DateOnly(2024, 2, 29);
    var token = TestContext.Current.CancellationToken;

    await Assert.ThrowsAsync<ArgumentOutOfRangeException>("endDate", () => action switch
    {
      nameof(BromcomClient.GetClubsAsync) => (Task)api.School.GetClubsAsync(start, end, token),
      _ => api.School.GetClubAttendancesAsync(start, end, [], token)
    });
    Assert.Empty(api.Requests);
  }

  [Fact]
  public async Task GetClubAttendances_EmptyStudentFilter_ReturnsEmptyWithoutSending()
  {
    using var api = new TestApi();

    var result = await api.School.GetClubAttendancesAsync(new DateOnly(2024, 2, 29), studentIds: [],
      cancellationToken: TestContext.Current.CancellationToken);

    Assert.Empty(result);
    Assert.Empty(api.Requests);
  }
}
