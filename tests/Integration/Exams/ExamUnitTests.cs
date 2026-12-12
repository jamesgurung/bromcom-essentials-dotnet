namespace BromcomEssentials.Tests.Integration.Exams;

[Trait("Category", "Integration")]
[Trait("Feature", "Exams")]
[Trait("Infrastructure", "InProcess")]
public class ExamUnitTests
{
  [Fact]
  public async Task GetExamUnits_SparseSeasonSelection_JoinsSelectedOptionsQualificationsAndCandidates()
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/Series" => TestApi.Rows(
        new { seriesID = 100, seasonID = 10 }, new { seriesID = 200, seasonID = 20 }, new { seriesID = 300, seasonID = 30 }),
      "/v2/ExamOptions" => TestApi.Rows(
        new { examOptionID = 51, seriesID = 100, qualificationID = 17, boardID = 1, levelName = "Option level",
          itemTypeDescription = " Unit ", examOptionCode = " X01 ", examOptionBoardTitle = " Art ", qcaNumber = " Q1 ",
          submitted = true, examOptionFee = 12.75m },
        new { examOptionID = 52, seriesID = 200 },
        new { examOptionID = 53, seriesID = 300, boardID = 1, levelName = " Fallback " }),
      "/v2/Boards" => TestApi.Rows(new { boardID = 1, boardShortName = " Board A " }, new { boardID = 2, boardShortName = " Board B " }),
      "/v2/ExamQualifications" => TestApi.Rows(
        new { qualificationCode = "No option" }, new { examOptionID = 52, qualificationCode = "Other season" },
        new { examOptionID = 51, qualificationCode = " R17 ", qualificationBoardTitle = " Arts ", examLevelName = " Advanced ", boardID = 2 }),
      "/v2/ExamEntries" => TestApi.Rows(
        new { examOptionID = 51, candidateID = 81, candidateEntryID = 91, submissionFlag = " Sent " },
        new { examOptionID = 53, candidateID = 83, candidateEntryID = 93 },
        new { examOptionID = 53, candidateID = 84, candidateEntryID = 94 },
        new { examOptionID = 53, candidateID = 82, candidateEntryID = 92, submissionFlag = " Sent " }),
      "/v2/Candidates" => TestApi.Rows(
        new { personID = 413, seasonID = 30 }, new { candidateID = 83, seasonID = 30 }, new { candidateID = 84, personID = 414 },
        new { candidateID = 81, seasonID = 10, personID = 411 }, new { candidateID = 82, seasonID = 20, personID = 412 }),
      _ => throw new InvalidOperationException(request.Path)
    });

    var units = await api.School.GetExamUnitsAsync([30, 10, 10], includeEntries: true, cancellationToken: TestContext.Current.CancellationToken);

    api.AssertGets("/v2/Series", "/v2/ExamOptions", "/v2/Boards", "/v2/ExamQualifications", "/v2/ExamEntries", "/v2/Candidates");
    Assert.Equal([51, 53], units.Select(unit => unit.Id).Order());
    var art = Assert.Single(units, unit => unit.Id == 51);
    Assert.Equal(10, art.SeasonId);
    Assert.Equal(17, art.QualificationId);
    Assert.Equal("R17", art.QualificationCode);
    Assert.Equal("Arts", art.QualificationTitle);
    Assert.Equal("Board B", art.ExamBoard);
    Assert.Equal("Advanced", art.Level);
    Assert.Equal("Unit", art.Description);
    Assert.Equal("X01", art.Code);
    Assert.Equal("Art", art.Title);
    Assert.Equal("Q1", art.QcaNumber);
    Assert.True(art.IsSubmitted);
    Assert.Equal(12.75m, art.Fee);
    var entry = Assert.Single(art.Entries!);
    Assert.Equal(91, entry.Id);
    Assert.Equal(411, entry.StudentId);
    Assert.Equal("Sent", entry.Status);

    var other = Assert.Single(units, unit => unit.Id == 53);
    Assert.Equal(30, other.SeasonId);
    Assert.Equal("Board A", other.ExamBoard);
    Assert.Equal("Fallback", other.Level);
    Assert.Null(other.QualificationCode);
    Assert.Empty(other.Entries!);

    Assert.All(api.Requests, request =>
    {
      Assert.Equal("173", request.Query("schoolId"));
      var expectedFilter = request.Path switch
      {
        "/v2/Series" or "/v2/Candidates" => "seasonID>=10 and seasonID<=30",
        "/v2/ExamOptions" => "seriesID>=100 and seriesID<=300",
        "/v2/ExamQualifications" or "/v2/ExamEntries" => "examOptionID>=51 and examOptionID<=53",
        "/v2/Boards" => "",
        _ => throw new InvalidOperationException(request.Path)
      };
      Assert.Equal(expectedFilter + "{page:0}", request.EntityFilter);
    });
  }

  [Fact]
  public async Task GetExamUnits_IncompleteSeriesAndOptions_StopsBeforeLoadingRelatedData()
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/Series" => TestApi.Rows(new { seriesID = 100, seasonID = 10 }, new { seasonID = 10 }, new { seriesID = 200 }),
      "/v2/ExamOptions" => TestApi.Rows(new { seriesID = 100 }, new { examOptionID = 51 }, new { seriesID = 200, examOptionID = 52 }),
      _ => throw new InvalidOperationException(request.Path)
    });

    var units = await api.Client.GetExamUnitsAsync(726, includeEntries: true, cancellationToken: TestContext.Current.CancellationToken);

    Assert.Empty(units);
    api.AssertGets("/v2/Series", "/v2/ExamOptions");
    var options = Assert.Single(api.Requests, request => request.Path == "/v2/ExamOptions");
    Assert.Equal("seriesID>=100 and seriesID<=100{page:0}", options.EntityFilter);
  }

  [Fact]
  public async Task GetExamUnits_AllSeasons_JoinsEntriesWithoutRequiringCandidateSeason()
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/Series" => TestApi.Rows(new { seriesID = 100, seasonID = 10 }),
      "/v2/ExamOptions" => TestApi.Rows(new { examOptionID = 51, seriesID = 100 }),
      "/v2/Boards" or "/v2/ExamQualifications" => TestApi.Rows(),
      "/v2/ExamEntries" => TestApi.Rows(new { examOptionID = 51, candidateID = 81, candidateEntryID = 91 }),
      "/v2/Candidates" => TestApi.Rows(new { candidateID = 81, personID = 411 }),
      _ => throw new InvalidOperationException(request.Path)
    });

    var units = await api.Client.GetExamUnitsAsync(726, includeEntries: true, cancellationToken: TestContext.Current.CancellationToken);

    api.AssertGets("/v2/Series", "/v2/ExamOptions", "/v2/Boards", "/v2/ExamQualifications", "/v2/ExamEntries", "/v2/Candidates");
    var entry = Assert.Single(Assert.Single(units).Entries!);
    Assert.Equal(411, entry.StudentId);
    Assert.Equal("{page:0}", Assert.Single(api.Requests, request => request.Path == "/v2/Candidates").EntityFilter);
  }

  [Theory]
  [InlineData(null, false)]
  [InlineData(false, false)]
  [InlineData(true, true)]
  public async Task GetExamUnits_NoEntries_OnlyLoadsEntriesWhenRequested(bool? includeEntries, bool expectLookup)
  {
    using var api = new TestApi(request => request.Path switch
    {
      "/v2/Series" => TestApi.Rows(new { seriesID = 100, seasonID = 10 }),
      "/v2/ExamOptions" => TestApi.Rows(new { examOptionID = 51, seriesID = 100 }),
      "/v2/Boards" or "/v2/ExamQualifications" or "/v2/ExamEntries" => TestApi.Rows(),
      _ => throw new InvalidOperationException(request.Path)
    });

    var units = await api.Client.GetExamUnitsAsync(726, includeEntries: includeEntries, cancellationToken: TestContext.Current.CancellationToken);

    var unit = Assert.Single(units);
    if (expectLookup)
    {
      api.AssertGets("/v2/Series", "/v2/ExamOptions", "/v2/Boards", "/v2/ExamQualifications", "/v2/ExamEntries");
      Assert.Empty(unit.Entries!);
      Assert.Contains(api.Requests, request => request.Path == "/v2/ExamEntries");
    }
    else
    {
      api.AssertGets("/v2/Series", "/v2/ExamOptions", "/v2/Boards", "/v2/ExamQualifications");
      Assert.Null(unit.Entries);
      Assert.DoesNotContain(api.Requests, request => request.Path == "/v2/ExamEntries");
    }
    Assert.DoesNotContain(api.Requests, request => request.Path == "/v2/Candidates");
    Assert.All(api.Requests, request => Assert.Equal("726", request.Query("schoolId")));
  }

  [Fact]
  public async Task GetExamUnits_NullSeasonFilter_RequestsAllSeries()
  {
    using var api = new TestApi();

    var units = await api.School.GetExamUnitsAsync(null, cancellationToken: TestContext.Current.CancellationToken);

    Assert.Empty(units);
    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/Series", request.Path);
    Assert.Equal("{page:0}", request.EntityFilter);
  }
}
