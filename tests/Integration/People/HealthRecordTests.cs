namespace BromcomEssentials.Tests.Integration.People;

[Trait("Category", "Integration")]
[Trait("Feature", "People")]
[Trait("Infrastructure", "InProcess")]
public class HealthRecordTests
{
  [Theory]
  [InlineData(null)]
  [InlineData(" ")]
  [InlineData(" nOn ")]
  public async Task GetMedicalConditionsAsync_MissingConditionName_ExcludesPlaceholderRows(string? excludedName)
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { personID = 9, medicalConditionName = excludedName },
      new { personID = 7, medicalConditionName = "EPI", medicalConditionDescription = "Epilepsy" },
      new { personID = 7, medicalConditionName = "AST", medicalConditionDescription = " Asthma ",
        medicalConditionTypeDescription = " Respiratory ", medicalConditionRemark = " ",
        informationReceivedOn = "2024-02-29T10:11:12Z" }));

    var result = await api.School.GetMedicalConditionsAsync([7, 9, 7], TestContext.Current.CancellationToken);

    Assert.Equal(["Asthma", "Epilepsy"], result.Select(row => row.Description));
    var condition = result[0];
    Assert.Equal(7, condition.PersonId);
    Assert.Equal("Asthma", condition.Description);
    Assert.Equal("Respiratory", condition.Type);
    Assert.Null(condition.Notes);
    Assert.Equal(new DateTime(2024, 2, 29, 10, 11, 12, DateTimeKind.Utc), condition.InformationReceivedOn);
    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/PersonMedicalConditions", request.Path);
    Assert.Equal("(personID=7 or personID=9){page:0}", request.EntityFilter);
  }

  [Fact]
  public async Task GetDietaryNeedsAsync_NullPersonFilter_MapsAndOrdersAllRows()
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { personID = 8, dietaryNeedDescription = "Halal" },
      new { personID = 7, dietaryNeedDescription = "Vegan" },
      new { personID = 7, dietaryNeedDescription = " Gluten free ", dietaryNeedRemark = " Please check ",
        informationReceivedOn = "2024-02-29T09:15:39Z" }));

    var needs = await api.School.GetDietaryNeedsAsync(cancellationToken: TestContext.Current.CancellationToken);

    Assert.Equal([7, 7, 8], needs.Select(n => n.PersonId));
    Assert.Equal(["Gluten free", "Vegan", "Halal"], needs.Select(n => n.Description));
    Assert.Equal("Please check", needs[0].Notes);
    Assert.Equal(new DateTime(2024, 2, 29, 9, 15, 39, DateTimeKind.Utc), needs[0].InformationReceivedOn);
    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/PersonDietaryNeeds", request.Path);
    Assert.Equal("{page:0}", request.EntityFilter);
  }

  [Fact]
  public async Task GetDisabilitiesAsync_SelectedPeople_MapsAndOrdersDescriptions()
  {
    using var api = new TestApi(_ => TestApi.Rows(new { personID = 9, disabilityDescription = "Visual" },
      new { personID = 7, disabilityDescription = " Mobility " }, new { personID = 7, disabilityDescription = "Hearing" }));

    var result = await api.School.GetDisabilitiesAsync([7, 9], TestContext.Current.CancellationToken);

    Assert.Equal([7, 7, 9], result.Select(d => d.PersonId));
    Assert.Equal(["Hearing", "Mobility", "Visual"], result.Select(d => d.Description));
    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/Disabilities", request.Path);
    Assert.Equal("(personID=7 or personID=9){page:0}", request.EntityFilter);
  }
}
