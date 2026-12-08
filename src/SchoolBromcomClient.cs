namespace BromcomEssentials;

/// <summary>Bromcom client bound to a school.</summary>
/// <remarks>A null collection filter includes all values. An empty collection filter returns an empty result without making an API request.</remarks>
public sealed class SchoolBromcomClient : IDisposable
{
  private readonly BromcomClient _client;
  private readonly int _schoolId;

  /// <summary>Initialises a new instance of the <see cref="SchoolBromcomClient"/> class.</summary>
  /// <param name="applicationId">The Bromcom Partner API application ID.</param>
  /// <param name="applicationSecret">The Bromcom Partner API application secret.</param>
  /// <param name="schoolId">The Bromcom school identifier.</param>
  /// <param name="httpClient">Optional HTTP client to use for requests. When omitted, the client creates and owns one.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="applicationId"/> or <paramref name="applicationSecret"/> is blank.</exception>
  /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="schoolId"/> is not positive.</exception>
  public SchoolBromcomClient(string applicationId, string applicationSecret, int schoolId, HttpClient? httpClient = null)
  {
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(schoolId);
    _client = new(applicationId, applicationSecret, httpClient);
    _schoolId = schoolId;
  }

  /// <summary>Gets classes active at the current UTC date and time, including classes with no end date.</summary>
  public Task<IReadOnlyList<SchoolClass>> GetClassesAsync(CancellationToken cancellationToken = default) =>
    _client.GetClassesAsync(_schoolId, cancellationToken);

  /// <summary>Gets students on roll today, including contacts, imported KS2 results, classes, and timetables.</summary>
  public Task<IReadOnlyList<Student>> GetStudentsAsync(CancellationToken cancellationToken = default) =>
    GetStudentsAsync(null, cancellationToken);

  /// <summary>Gets students on roll at any point from the specified date through today (UTC), inclusive. Null selects students on roll today.</summary>
  /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="onRollSince"/> is after today.</exception>
  public Task<IReadOnlyList<Student>> GetStudentsAsync(DateOnly? onRollSince, CancellationToken cancellationToken = default) =>
    _client.GetStudentsAsync(_schoolId, onRollSince, cancellationToken);

  /// <summary>Gets staff, including classes and timetables.</summary>
  public Task<IReadOnlyList<Staff>> GetStaffAsync(CancellationToken cancellationToken = default) =>
    _client.GetStaffAsync(_schoolId, cancellationToken);

  /// <summary>Gets person and photo identifiers.</summary>
  public Task<IReadOnlyList<PersonPhotoId>> GetPhotoIdsAsync(CancellationToken cancellationToken = default) =>
    _client.GetPhotoIdsAsync(_schoolId, cancellationToken);

  /// <summary>Gets the image for an encrypted photo identifier.</summary>
  public Task<byte[]> GetPhotoAsync(string photoId, CancellationToken cancellationToken = default) =>
    _client.GetPhotoAsync(photoId, cancellationToken);

  /// <summary>Gets student documents, with optional inclusive creation start date and student filters.</summary>
  public Task<IReadOnlyList<StudentDocument>> GetStudentDocumentsAsync(DateOnly? startDate = null, IList<int>? studentIds = null,
    CancellationToken cancellationToken = default) =>
    _client.GetStudentDocumentsAsync(_schoolId, startDate, studentIds, cancellationToken);

  /// <summary>Gets the decoded file content for a student document object identifier.</summary>
  public Task<byte[]> GetStudentDocumentContentAsync(int documentId, CancellationToken cancellationToken = default) =>
    _client.GetStudentDocumentContentAsync(_schoolId, documentId, cancellationToken);

  /// <summary>Gets student communication logs, with optional student, inclusive start date, and direction filters.</summary>
  public Task<IReadOnlyList<StudentCommunicationLog>> GetStudentCommunicationLogsAsync(int? studentId = null, DateOnly? startDate = null,
    CommunicationLogDirection? direction = null, CancellationToken cancellationToken = default) =>
    _client.GetStudentCommunicationLogsAsync(_schoolId, studentId, startDate, direction, cancellationToken);

  /// <summary>Gets medical conditions, excluding blank and NON condition names, with an optional person filter.</summary>
  public Task<IReadOnlyList<PersonMedicalCondition>> GetMedicalConditionsAsync(IList<int>? personIds = null, CancellationToken cancellationToken = default) =>
    _client.GetMedicalConditionsAsync(_schoolId, personIds, cancellationToken);

  /// <summary>Gets dietary needs with an optional person filter.</summary>
  public Task<IReadOnlyList<PersonDietaryNeed>> GetDietaryNeedsAsync(IList<int>? personIds = null, CancellationToken cancellationToken = default) =>
    _client.GetDietaryNeedsAsync(_schoolId, personIds, cancellationToken);

  /// <summary>Gets disabilities with an optional person filter.</summary>
  public Task<IReadOnlyList<PersonDisability>> GetDisabilitiesAsync(IList<int>? personIds = null, CancellationToken cancellationToken = default) =>
    _client.GetDisabilitiesAsync(_schoolId, personIds, cancellationToken);

  /// <summary>Gets clubs that are active today (UTC).</summary>
  public Task<IReadOnlyList<Club>> GetClubsAsync(CancellationToken cancellationToken = default) =>
    _client.GetClubsAsync(_schoolId, cancellationToken);

  /// <summary>Gets clubs that are active at any point in an inclusive date range.</summary>
  public Task<IReadOnlyList<Club>> GetClubsAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default) =>
    _client.GetClubsAsync(_schoolId, startDate, endDate, cancellationToken);

  /// <summary>Gets club attendance records for a date range, with an optional student filter.</summary>
  public Task<IReadOnlyList<ClubStudentAttendance>> GetClubAttendancesAsync(DateOnly startDate, DateOnly? endDate = null,
    IList<int>? studentIds = null, CancellationToken cancellationToken = default) =>
    _client.GetClubAttendancesAsync(_schoolId, startDate, endDate, studentIds, cancellationToken);

  /// <summary>Gets attendance periods starting within a date range, with no upper bound when the end date is omitted.</summary>
  public Task<IReadOnlyList<AttendancePeriod>> GetAttendancePeriodsAsync(DateOnly startDate, DateOnly? endDate = null,
    CancellationToken cancellationToken = default) =>
    _client.GetAttendancePeriodsAsync(_schoolId, startDate, endDate, cancellationToken);

  /// <summary>Gets morning and afternoon attendance marks for the week containing a date, with an optional student filter.</summary>
  public Task<IReadOnlyList<StudentWeeklyAttendance>> GetAttendancesByWeekAsync(DateOnly date,
    IList<int>? studentIds = null, CancellationToken cancellationToken = default) =>
    _client.GetAttendancesByWeekAsync(_schoolId, date, studentIds, cancellationToken);

  /// <summary>Gets period attendance marks for a date range, with optional period and student filters.</summary>
  public Task<IReadOnlyList<PeriodAttendance>> GetAttendancesAsync(DateOnly startDate, DateOnly? endDate = null, IList<string>? periodNames = null,
    IList<int>? studentIds = null, CancellationToken cancellationToken = default) =>
    _client.GetAttendancesAsync(_schoolId, startDate, endDate, periodNames, studentIds, cancellationToken);

  /// <summary>Sets an attendance mark with the current UTC date and time and a blank nature of activity.</summary>
  public Task SetAttendanceAsync(int studentId, int calendarId, string? attendanceMark, int minutesLate,
    string? attendanceComment, int attendanceTakenBy, CancellationToken cancellationToken = default) =>
    _client.SetAttendanceAsync(_schoolId, studentId, calendarId, attendanceMark, minutesLate, attendanceComment, attendanceTakenBy, cancellationToken);

  /// <summary>Gets user defined field data, with optional entity type, identifier, field type, and value filters.</summary>
  public Task<IReadOnlyList<UdfData>> GetUdfDataAsync(string? entityType = null, int? id = null, string? type = null,
    string? value = null, CancellationToken cancellationToken = default) =>
    _client.GetUdfDataAsync(_schoolId, entityType, id, type, value, cancellationToken);

  /// <summary>Gets staff absences that overlap a date range.</summary>
  public Task<IReadOnlyList<StaffAbsence>> GetStaffAbsencesAsync(DateOnly startDate, DateOnly? endDate = null,
    CancellationToken cancellationToken = default) =>
    _client.GetStaffAbsencesAsync(_schoolId, startDate, endDate, cancellationToken);

  /// <summary>Gets student detentions for a date range, with an optional student filter.</summary>
  public Task<IReadOnlyList<Detention>> GetDetentionsAsync(DateOnly startDate, DateOnly? endDate = null,
    IList<int>? studentIds = null, CancellationToken cancellationToken = default) =>
    _client.GetDetentionsAsync(_schoolId, startDate, endDate, studentIds, cancellationToken);

  /// <summary>Gets exclusions with optional student and inclusive start date filters.</summary>
  public Task<IReadOnlyList<Exclusion>> GetExclusionsAsync(int? studentId = null, DateOnly? startDate = null,
    CancellationToken cancellationToken = default) =>
    _client.GetExclusionsAsync(_schoolId, studentId, startDate, cancellationToken);

  /// <summary>Gets room covers for a date range.</summary>
  public Task<IReadOnlyList<RoomCover>> GetRoomCoversAsync(DateOnly startDate, DateOnly? endDate = null,
    CancellationToken cancellationToken = default) =>
    _client.GetRoomCoversAsync(_schoolId, startDate, endDate, cancellationToken);

  /// <summary>Gets staff covers for a date range.</summary>
  public Task<IReadOnlyList<StaffCover>> GetStaffCoversAsync(DateOnly startDate, DateOnly? endDate = null,
    CancellationToken cancellationToken = default) =>
    _client.GetStaffCoversAsync(_schoolId, startDate, endDate, cancellationToken);

  /// <summary>Gets parental consent records, with optional consent type and student filters.</summary>
  public Task<IReadOnlyList<ParentalConsent>> GetParentalConsentAsync(string? consentType = null,
    IList<int>? studentIds = null, CancellationToken cancellationToken = default) =>
    _client.GetParentalConsentAsync(_schoolId, consentType, studentIds, cancellationToken);

  /// <summary>Gets behaviour event types active today (UTC).</summary>
  public Task<IReadOnlyList<BehaviourType>> GetBehaviourTypesAsync(CancellationToken cancellationToken = default) =>
    _client.GetBehaviourTypesAsync(_schoolId, cancellationToken);

  /// <summary>Gets behaviour outcomes active today (UTC).</summary>
  public Task<IReadOnlyList<BehaviourOutcome>> GetBehaviourOutcomesAsync(CancellationToken cancellationToken = default) =>
    _client.GetBehaviourOutcomesAsync(_schoolId, cancellationToken);

  /// <summary>Gets behaviour events for a date range, with optional student, event type, and processing status filters.</summary>
  public Task<IReadOnlyList<BehaviourEvent>> GetBehaviourEventsAsync(DateOnly startDate, DateOnly? endDate = null,
    IList<int>? studentIds = null, IList<int>? eventTypeIds = null, bool? isProcessed = null,
    bool includeClassifications = false, bool includeOutcomes = false, CancellationToken cancellationToken = default) =>
    _client.GetBehaviourEventsAsync(_schoolId, startDate, endDate, studentIds, eventTypeIds, isProcessed, includeClassifications, includeOutcomes, cancellationToken);

  /// <summary>Creates or updates a behaviour event record.</summary>
  public Task SetBehaviourEventAsync(BehaviourEventRequest ev, CancellationToken cancellationToken = default) =>
    _client.SetBehaviourEventAsync(_schoolId, ev, cancellationToken);

  /// <summary>Gets departments, subjects, and department staff membership.</summary>
  public Task<IReadOnlyList<Department>> GetDepartmentsAsync(CancellationToken cancellationToken = default) =>
    _client.GetDepartmentsAsync(_schoolId, cancellationToken);

  /// <summary>Gets assessment columns, with optional term and year group filters.</summary>
  public Task<IReadOnlyList<AssessmentColumn>> GetColumnsAsync(string? term = null, int? yearGroup = null,
    CancellationToken cancellationToken = default) =>
    _client.GetColumnsAsync(_schoolId, term, yearGroup, cancellationToken);

  /// <summary>Gets assessment results with optional academic year, term, year group, and student filters.</summary>
  public Task<IReadOnlyList<AssessmentResult>> GetResultsAsync(int? academicYearStart = null, string? term = null, int? yearGroup = null,
    bool gradesOnly = false, IList<int>? studentIds = null, CancellationToken cancellationToken = default) =>
    _client.GetResultsAsync(_schoolId, academicYearStart, term, yearGroup, gradesOnly, studentIds, cancellationToken);

  /// <summary>Creates or updates an assessment result with the current UTC result and modification dates.</summary>
  public Task SetResultAsync(AssessmentResultRequest result, CancellationToken cancellationToken = default) =>
    _client.SetResultAsync(_schoolId, result, cancellationToken);

  /// <summary>Gets exam seasons with an optional inclusive start date.</summary>
  public Task<IReadOnlyList<ExamSeason>> GetExamSeasonsAsync(DateOnly? startDate = null, CancellationToken cancellationToken = default) =>
    _client.GetExamSeasonsAsync(_schoolId, startDate, cancellationToken);

  /// <summary>Gets exam units for the selected seasons, optionally including candidate entries.</summary>
  public Task<IReadOnlyList<ExamUnit>> GetExamUnitsAsync(IList<int>? seasonIds = null, bool? includeEntries = false,
    CancellationToken cancellationToken = default) =>
    _client.GetExamUnitsAsync(_schoolId, seasonIds, includeEntries, cancellationToken);

  /// <summary>Releases the owned client.</summary>
  public void Dispose()
  {
    _client.Dispose();
    GC.SuppressFinalize(this);
  }
}
