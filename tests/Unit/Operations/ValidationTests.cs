namespace BromcomEssentials.Tests.Unit.Operations;

[Trait("Category", "Unit")]
[Trait("Feature", "Operations")]
public class ValidationTests
{
  [Theory]
  [InlineData("absences")]
  [InlineData("detentions")]
  [InlineData("rooms")]
  [InlineData("staff cover")]
  [InlineData("behaviour")]
  public async Task Read_ReversedDateRange_RejectsEndDateBeforeRequest(string read)
  {
    using var api = new TestApi();
    var start = new DateOnly(2024, 3, 1);
    var end = new DateOnly(2024, 2, 29);
    var token = TestContext.Current.CancellationToken;
    await Assert.ThrowsAsync<ArgumentOutOfRangeException>("endDate", () => read switch
    {
      "absences" => api.School.GetStaffAbsencesAsync(start, end, token),
      "detentions" => api.School.GetDetentionsAsync(start, end, cancellationToken: token),
      "rooms" => api.School.GetRoomCoversAsync(start, end, token),
      "staff cover" => api.School.GetStaffCoversAsync(start, end, token),
      "behaviour" => api.School.GetBehaviourEventsAsync(start, end, cancellationToken: token),
      _ => throw new ArgumentOutOfRangeException(nameof(read))
    });
    Assert.Empty(api.Requests);
  }

  [Theory]
  [InlineData("detentions")]
  [InlineData("consents")]
  [InlineData("event students")]
  [InlineData("event types")]
  [InlineData("results")]
  public async Task Read_EmptyCollection_ReturnsEmptyWithoutRequest(string filter)
  {
    using var api = new TestApi();
    var date = new DateOnly(2024, 2, 29);
    var token = TestContext.Current.CancellationToken;
    var count = filter switch
    {
      "detentions" => (await api.School.GetDetentionsAsync(date, studentIds: [], cancellationToken: token)).Count,
      "consents" => (await api.School.GetParentalConsentAsync(studentIds: [], cancellationToken: token)).Count,
      "event students" => (await api.School.GetBehaviourEventsAsync(date, studentIds: [], cancellationToken: token)).Count,
      "event types" => (await api.School.GetBehaviourEventsAsync(date, eventTypeIds: [], cancellationToken: token)).Count,
      "results" => (await api.School.GetResultsAsync(studentIds: [], cancellationToken: token)).Count,
      _ => throw new ArgumentOutOfRangeException(nameof(filter))
    };
    Assert.Equal(0, count);
    Assert.Empty(api.Requests);
  }

  [Theory]
  [InlineData(1899)]
  [InlineData(9999)]
  public async Task GetResults_AcademicYearOutsideRange_RejectsYearBeforeRequest(int year)
  {
    using var api = new TestApi();
    await Assert.ThrowsAsync<ArgumentOutOfRangeException>("academicYearStart", () =>
      api.School.GetResultsAsync(year, cancellationToken: TestContext.Current.CancellationToken));
    Assert.Empty(api.Requests);
  }

  [Theory]
  [InlineData("behaviour", "ev")]
  [InlineData("assessment", "result")]
  public async Task Write_NullRequest_RejectsArgumentBeforeRequest(string action, string parameter)
  {
    using var api = new TestApi();
    var token = TestContext.Current.CancellationToken;
    await Assert.ThrowsAsync<ArgumentNullException>(parameter, () => action == "behaviour"
      ? api.School.SetBehaviourEventAsync(null!, token)
      : api.School.SetResultAsync(null!, token));
    Assert.Empty(api.Requests);
  }

  [Theory]
  [InlineData(null, typeof(ArgumentNullException))]
  [InlineData("", typeof(ArgumentException))]
  [InlineData("  ", typeof(ArgumentException))]
  public async Task SetResult_BlankValue_RejectsValueBeforeRequest(string? value, Type exception)
  {
    using var api = new TestApi();
    var result = new AssessmentResultRequest
    {
      StudentId = 1, AssessmentTypeId = 2, TermId = 3, YearGroupId = 4, SubjectId = 5, ModifiedBy = 6, Result = value!
    };
    await Assert.ThrowsAsync(exception, () => api.School.SetResultAsync(result, TestContext.Current.CancellationToken));
    Assert.Empty(api.Requests);
  }
}
