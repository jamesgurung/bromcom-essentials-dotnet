namespace BromcomEssentials.Tests.Integration.Operations;

[Trait("Category", "Integration")]
[Trait("Infrastructure", "InProcess")]
[Trait("Feature", "Operations")]
public class QueryTests
{
  [Theory]
  [InlineData(null, null, null, null, "")]
  [InlineData("", null, null, "", "entityType='' and userDefinedFieldValue=''")]
  [InlineData("P'1", 43, "Tutor's choice", "A&B", "entityType='P''1' and entityID=43 and userDefinedFieldTypeName='Tutor''s choice' and userDefinedFieldValue='A&B'")]
  public async Task GetUdfData_OptionalFilters_EncodesExactValuesAndPreservesRowOrder(
    string? entity, int? id, string? type, string? value, string expectedFilter)
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { entityID = 43, entityType = "P'1", userDefinedFieldTypeName = "Tutor's choice", userDefinedFieldValue = "A&B" },
      new { entityID = 8, entityType = "Other" }));
    var rows = await api.School.GetUdfDataAsync(entity, id, type, value, TestContext.Current.CancellationToken);

    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/UserDefinedFieldsData", request.Path);
    Assert.Equal("173", request.Query("schoolId"));
    Assert.Equal(expectedFilter + "{page:0}", request.EntityFilter);
    Assert.Equal([43, 8], rows.Select(row => row.Id));
    Assert.Equal(("P'1", "Tutor's choice", "A&B"), (rows[0].EntityType, rows[0].Type, rows[0].Value));
  }

  [Theory]
  [InlineData("types", "/v2/BehaviourEvents")]
  [InlineData("outcomes", "/v2/BehaviourOutcomes")]
  public async Task GetBehaviourLookups_ActiveRows_MapsCodesAndSortsByName(string lookup, string path)
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/BehaviourEvents" => TestApi.Rows(
        new { eventID = 2, eventName = " Z ", eventDescription = " Zeta " },
        new { eventID = 5, eventName = " A ", eventDescription = " Alpha " }),
      "/v2/BehaviourOutcomes" => TestApi.Rows(
        new { outcomeID = 2, outcomeName = " Z ", outcomeDescription = " Zeta " },
        new { outcomeID = 5, outcomeName = " A ", outcomeDescription = " Alpha " }),
      _ => throw new InvalidOperationException(request.Path)
    });
    var token = TestContext.Current.CancellationToken;
    var before = DateOnly.FromDateTime(DateTime.UtcNow);
    var rows = lookup == "types"
      ? (await api.School.GetBehaviourTypesAsync(token)).Select(row => (row.Id, row.Code, row.Name))
      : (await api.School.GetBehaviourOutcomesAsync(token)).Select(row => (row.Id, row.Code, row.Name));
    var after = DateOnly.FromDateTime(DateTime.UtcNow);

    var request = Assert.Single(api.Requests);
    Assert.Equal(path, request.Path);
    Assert.Contains(request.EntityFilter, new[] { before, after }.Select(day => FormattableString.Invariant(
      $"(endDate>='{day:yyyy-MM-dd}T00:00:00' or isnull(endDate,'')='') and startDate<'{day.AddDays(1):yyyy-MM-dd}T00:00:00'{{page:0}}")));
    Assert.Equal([(5, "A", "Alpha"), (2, "Z", "Zeta")], rows);
  }

  [Fact]
  public async Task GetColumns_AssessmentRows_MapsIdentifiersAndSkipsBlankTypes()
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { assessmentTypeName = " " },
      new { assessmentTypeID = 5, assessmentTypeName = "Target", subjectName = "Music", yearGroupName = "8", termName = "Summer's end" },
      new { assessmentTypeID = 10, assessmentTypeName = "Grade", subjectName = "Music", yearGroupName = "8", termName = "Summer's end" },
      new { assessmentTypeID = 9, assessmentTypeName = " Grade ", subjectID = 7, subjectName = " Music ",
        yearGroupID = 11, yearGroupName = "8", termID = 3, termName = " Summer's end " }));
    var columns = await api.School.GetColumnsAsync("Summer's end", 8, TestContext.Current.CancellationToken);

    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/AssociationAssessmentColumns", request.Path);
    Assert.Equal("termName='Summer''s end' and yearGroupName='8'{page:0}", request.EntityFilter);
    Assert.Equal([9, 10, 5], columns.Select(row => row.Id));
    var column = columns[0];
    Assert.Equal((9, "Grade"), (column.Id, column.Type));
    Assert.Equal((7, "Music"), (column.SubjectId, column.Subject));
    Assert.Equal((3, "Summer's end"), (column.TermId, column.Term));
    Assert.Equal((11, 8), (column.YearGroupId, column.YearGroup));
  }

  [Theory]
  [InlineData(null, "")]
  [InlineData(1900, "enteredDate>='1900-09-01' and enteredDate<'1901-09-01' and ")]
  [InlineData(9998, "enteredDate>='9998-09-01' and enteredDate<'9999-09-01' and ")]
  public async Task GetResults_AcademicYearBounds_FiltersAndMapsNonblankResults(int? year, string dateFilter)
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { studentID = 6, assessmentTypeName = " ", result = "A" },
      new { studentID = 6, assessmentTypeName = "Grade", result = " " },
      new { studentID = 9, studentResultID = 31, assessmentTypeName = " Grade ", result = " A ",
        yearGroupName = "8", subjectName = " Music ", termName = " Summer's end " },
      new { studentID = 3, studentResultID = 42, assessmentTypeName = "Grade", result = "B" }));

    var results = await api.Client.GetResultsAsync(98, year, "Summer's end", 8, gradesOnly: true,
      studentIds: [3, 9, 3], cancellationToken: TestContext.Current.CancellationToken);
    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/AssociationAssessmentResultsRaw", request.Path);
    Assert.Equal(dateFilter + "termName='Summer''s end' and yearGroupName='8' and isGrade='True' and (studentID=3 or studentID=9){page:0}",
      request.EntityFilter);
    Assert.Equal([42, 31], results.Select(row => row.Id));
    var last = results[1];
    Assert.Equal(9, last.StudentId);
    Assert.Equal(8, last.YearGroup);
    Assert.Equal(("Grade", "A", "Music", "Summer's end"), (last.Type, last.Result, last.Subject, last.Term));
  }
}
