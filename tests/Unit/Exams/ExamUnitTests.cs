namespace BromcomEssentials.Tests.Unit.Exams;

[Trait("Category", "Unit")]
[Trait("Feature", "Exams")]
public class ExamUnitTests
{
  [Fact]
  public async Task GetExamUnits_EmptySeasonFilter_ReturnsEmptyWithoutSending()
  {
    using var api = new TestApi();

    var units = await api.School.GetExamUnitsAsync([], cancellationToken: TestContext.Current.CancellationToken);

    Assert.Empty(units);
    Assert.Empty(api.Requests);
  }
}
