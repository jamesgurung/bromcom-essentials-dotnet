namespace BromcomEssentials.Tests.Unit.People;

[Trait("Category", "Unit")]
[Trait("Feature", "People")]
public class PeopleValidationTests
{
  [Theory]
  [InlineData("")]
  [InlineData("  ")]
  public async Task GetPhotoAsync_BlankIdentifier_RejectsBeforeSending(string photoId)
  {
    using var api = new TestApi();

    await Assert.ThrowsAsync<ArgumentException>(nameof(photoId),
      () => api.School.GetPhotoAsync(photoId, TestContext.Current.CancellationToken));

    Assert.Empty(api.Requests);
  }

  [Theory]
  [InlineData(0)]
  [InlineData(-1)]
  public async Task GetStudentDocumentContentAsync_NonPositiveId_RejectsBeforeSending(int documentId)
  {
    using var api = new TestApi();

    await Assert.ThrowsAsync<ArgumentOutOfRangeException>(nameof(documentId),
      () => api.School.GetStudentDocumentContentAsync(documentId, TestContext.Current.CancellationToken));

    Assert.Empty(api.Requests);
  }

  [Fact]
  public async Task GetStudentsAsync_FutureOnRollDate_RejectsBeforeSending()
  {
    using var api = new TestApi();

    await Assert.ThrowsAsync<ArgumentOutOfRangeException>("onRollSince",
      () => api.Client.GetStudentsAsync(TestApi.SchoolId, DateOnly.MaxValue, TestContext.Current.CancellationToken));

    Assert.Empty(api.Requests);
  }

  [Theory]
  [InlineData("Documents")]
  [InlineData("MedicalConditions")]
  [InlineData("DietaryNeeds")]
  [InlineData("Disabilities")]
  public async Task GetRecords_EmptyIdList_ReturnsEmptyWithoutSending(string feature)
  {
    using var api = new TestApi();
    var token = TestContext.Current.CancellationToken;

    IReadOnlyList<object> records = feature switch
    {
      "Documents" => await api.School.GetStudentDocumentsAsync(studentIds: [], cancellationToken: token),
      "MedicalConditions" => await api.School.GetMedicalConditionsAsync([], token),
      "DietaryNeeds" => await api.School.GetDietaryNeedsAsync([], token),
      "Disabilities" => await api.School.GetDisabilitiesAsync([], token),
      _ => throw new ArgumentOutOfRangeException(nameof(feature))
    };

    Assert.Empty(records);
    Assert.Empty(api.Requests);
  }
}
