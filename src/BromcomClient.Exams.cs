namespace BromcomEssentials;

public partial class BromcomClient
{
  /// <summary>Gets exam seasons with an optional inclusive start date.</summary>
  /// <param name="schoolId">The Bromcom school identifier.</param>
  /// <param name="startDate">The earliest season start date, or null to include all seasons.</param>
  /// <param name="cancellationToken">A token that can cancel the request.</param>
  /// <returns>A list of exam seasons ordered by start date and identifier.</returns>
  /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="schoolId"/> is not positive.</exception>
  /// <exception cref="ObjectDisposedException">Thrown when the client has been disposed.</exception>
  /// <exception cref="HttpRequestException">Thrown when the Bromcom API returns an unsuccessful status code.</exception>
  /// <exception cref="InvalidOperationException">Thrown when the Bromcom API response is invalid or unsuccessful.</exception>
  public async Task<IReadOnlyList<ExamSeason>> GetExamSeasonsAsync(int schoolId, DateOnly? startDate = null,
    CancellationToken cancellationToken = default)
  {
    ValidateRequest(schoolId);

    var filter = startDate is DateOnly start ? FormattableString.Invariant($"startDate>='{start:yyyy-MM-dd}T00:00:00'") : string.Empty;
    var seasons = await GetAsync<ExamSeasonContract>("/v2/Seasons", schoolId, filter, null, cancellationToken).ConfigureAwait(false);
    return seasons.Select(row => new { Row = row, Start = ParseDateOnly(row.StartDate), End = ParseDateOnly(row.EndDate) })
      .Where(x => x.Row.SeasonId.HasValue && x.Start.HasValue && x.End.HasValue).Select(x => new ExamSeason
      {
        Id = x.Row.SeasonId!.Value,
        Description = CleanString(x.Row.SeasonDescription),
        StartDate = x.Start!.Value,
        EndDate = x.End!.Value
      }).OrderBy(x => x.StartDate).ThenBy(x => x.Id).ToList();
  }

  /// <summary>Gets exam units for the selected seasons, optionally including candidate entries.</summary>
  /// <param name="schoolId">The Bromcom school identifier.</param>
  /// <param name="seasonIds">The seasons to include. Null includes all seasons and an empty list includes none.</param>
  /// <param name="includeEntries">Whether to include candidate entries for each unit.</param>
  /// <param name="cancellationToken">A token that can cancel the request.</param>
  /// <returns>A list of exam units with their qualification details.</returns>
  /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="schoolId"/> is not positive.</exception>
  /// <exception cref="ObjectDisposedException">Thrown when the client has been disposed.</exception>
  /// <exception cref="HttpRequestException">Thrown when the Bromcom API returns an unsuccessful status code.</exception>
  /// <exception cref="InvalidOperationException">Thrown when the Bromcom API response is invalid or unsuccessful.</exception>
  public async Task<IReadOnlyList<ExamUnit>> GetExamUnitsAsync(int schoolId, IList<int>? seasonIds = null, bool? includeEntries = false,
    CancellationToken cancellationToken = default)
  {
    ValidateRequest(schoolId);
    if (seasonIds is { Count: 0 }) return [];

    var selectedSeasonIds = seasonIds?.ToHashSet();
    var seasonFilter = selectedSeasonIds is null ? string.Empty : BuildIdRangeFilter("seasonID", selectedSeasonIds);
    var series = await GetAsync<ExamSeriesContract>("/v2/Series", schoolId, seasonFilter, null, cancellationToken).ConfigureAwait(false);
    var seasonsBySeriesId = series.Where(row => row.SeriesId.HasValue && row.SeasonId is int seasonId &&
        (selectedSeasonIds is null || selectedSeasonIds.Contains(seasonId)))
      .ToDictionary(row => row.SeriesId!.Value, row => row.SeasonId!.Value);
    if (seasonsBySeriesId.Count == 0) return [];

    var seriesFilter = BuildIdRangeFilter("seriesID", seasonsBySeriesId.Keys);
    var options = await GetAsync<ExamOptionContract>("/v2/ExamOptions", schoolId, seriesFilter, null, cancellationToken).ConfigureAwait(false);
    var selectedOptions = options.Where(row => row.ExamOptionId.HasValue && row.SeriesId is int seriesId && seasonsBySeriesId.ContainsKey(seriesId)).ToList();
    if (selectedOptions.Count == 0) return [];

    var optionIds = selectedOptions.Select(row => row.ExamOptionId!.Value).ToHashSet();
    var optionFilter = BuildIdRangeFilter("examOptionID", optionIds);
    var boards = await GetAsync<ExamBoardContract>("/v2/Boards", schoolId, string.Empty, null, cancellationToken).ConfigureAwait(false);
    var boardsById = boards.Where(row => row.BoardId.HasValue).ToDictionary(row => row.BoardId!.Value, row => CleanString(row.BoardShortName));
    var qualifications = await GetAsync<ExamQualificationContract>("/v2/ExamQualifications", schoolId, optionFilter, null, cancellationToken).ConfigureAwait(false);
    var qualificationsByOptionId = qualifications.Where(row => row.ExamOptionId is int id && optionIds.Contains(id))
      .DistinctBy(row => row.ExamOptionId).ToDictionary(row => row.ExamOptionId!.Value);

    var entriesByOptionId = includeEntries == true ? optionIds.ToDictionary(id => id, _ => new List<ExamEntry>()) : null;
    var units = new List<ExamUnit>();
    foreach (var option in selectedOptions)
    {
      var id = option.ExamOptionId!.Value;
      var qualification = qualificationsByOptionId.GetValueOrDefault(id);
      units.Add(new ExamUnit
      {
        Id = id,
        QualificationId = option.QualificationId,
        SeasonId = seasonsBySeriesId[option.SeriesId!.Value],
        QualificationCode = CleanString(qualification?.QualificationCode),
        QualificationTitle = CleanString(qualification?.QualificationBoardTitle),
        ExamBoard = (qualification?.BoardId ?? option.BoardId) is int boardId ? boardsById.GetValueOrDefault(boardId) : null,
        Level = CleanString(qualification?.ExamLevelName) ?? CleanString(option.LevelName),
        Description = CleanString(option.ItemTypeDescription),
        Code = CleanString(option.ExamOptionCode),
        Title = CleanString(option.ExamOptionBoardTitle),
        QcaNumber = CleanString(option.QcaNumber),
        IsSubmitted = option.Submitted,
        Fee = option.ExamOptionFee,
        Entries = entriesByOptionId?[id]
      });
    }

    if (entriesByOptionId is null) return units;

    var entries = await GetAsync<ExamEntryContract>("/v2/ExamEntries", schoolId, optionFilter, null, cancellationToken).ConfigureAwait(false);
    if (entries.Count == 0) return units;

    var candidates = await GetAsync<ExamCandidateContract>("/v2/Candidates", schoolId, seasonFilter, null, cancellationToken).ConfigureAwait(false);
    var studentIdsByCandidateId = candidates.Where(row => row.CandidateId.HasValue && row.PersonId.HasValue &&
        (selectedSeasonIds is null || row.SeasonId is int seasonId && selectedSeasonIds.Contains(seasonId)))
      .ToDictionary(row => row.CandidateId!.Value, row => row.PersonId!.Value);
    foreach (var entry in entries)
    {
      if (entry.ExamOptionId is not int optionId || !entriesByOptionId.TryGetValue(optionId, out var unitEntries) ||
        entry.CandidateEntryId is not int id ||
        entry.CandidateId is not int candidateId || !studentIdsByCandidateId.TryGetValue(candidateId, out var studentId))
      {
        continue;
      }

      unitEntries.Add(new ExamEntry { Id = id, StudentId = studentId, Status = CleanString(entry.SubmissionFlag) });
    }

    return units;
  }
}
