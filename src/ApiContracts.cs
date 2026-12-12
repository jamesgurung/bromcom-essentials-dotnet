using System.Text.Json.Serialization;

namespace BromcomEssentials;

internal sealed class ApiResponse<TData>
{
  public bool Success { get; set; }
  public List<TData>? Data { get; set; }
}

internal sealed class ClassContract
{
  public int ClassId { get; set; }
  public string? ClassName { get; set; }
}

internal sealed class UdfDataContract
{
  public string? EntityType { get; set; }
  public int EntityId { get; set; }
  public string? UserDefinedFieldTypeName { get; set; }
  public string? UserDefinedFieldValue { get; set; }
}

internal sealed class StudentFlatViewContract
{
  public int StudentId { get; set; }
  public string? PreferredFirstName { get; set; }
  public string? PreferredLastName { get; set; }
  public string? FirstName { get; set; }
  public string? LastName { get; set; }
  public string? GenderCode { get; set; }
  public string? DateOfBirth { get; set; }
  public string? StudentEmail { get; set; }
  public string? Upn { get; set; }
  public string? ExamNumber { get; set; }
  public string? AdmissionNumber { get; set; }
  public string? EthnicityCode { get; set; }
  public string? ProvisionName { get; set; }
  public string? GntFlag { get; set; }
  public string? EverFsm6Flag { get; set; }
  public string? InCareFlag { get; set; }
  public string? EalFlag { get; set; }
  public bool? PremiumPupilFlag { get; set; }
  public DateTimeOffset DateOfEntry { get; set; }
  public DateTimeOffset? DateOfLeaving { get; set; }
  public string? DualRegisteredWith { get; set; }
  public string? EnrolmentStateName { get; set; }
  public decimal? PresentPercentageWithEA { get; set; }
  public string? YearGroup { get; set; }
  public string? TutorGroupName { get; set; }
}

internal sealed class StudentImportedCtfAssessmentContract
{
  public int StudentId { get; set; }
  public string? Component { get; set; }
  public string? Result { get; set; }
  public DateTimeOffset? ResultDate { get; set; }
}

internal sealed class StudentContactContract
{
  public int StudentId { get; set; }
  public int ContactId { get; set; }
  public string? ContactRelationType { get; set; }
  public int ContactPriority { get; set; }
  public bool ParentResponsibility { get; set; }
  public string? ContactPriorityTelephoneNumber { get; set; }
}

internal sealed class PersonContract
{
  public int PersonId { get; set; }
  public string? Prefix { get; set; }
  public string? FirstName { get; set; }
  public string? LastName { get; set; }
  public string? PreferredFirstName { get; set; }
  public string? PreferredLastName { get; set; }
  public bool? IsDiscloseAddress { get; set; }
}

internal sealed class PersonCommunicationsContract
{
  public int PersonId { get; set; }
  public string? HomeAddress { get; set; }
  public string? MobileTelephone { get; set; }
  public string? HomeTelephone { get; set; }
  public string? WorkTelephone { get; set; }
  public string? HomeEmail { get; set; }
  public string? WorkEmail { get; set; }
}

internal sealed class PersonPhotoContract
{
  public int? PersonId { get; set; }
  public string? Photo { get; set; }
}

internal sealed class StudentDocumentContract
{
  public int StudentId { get; set; }
  public int ObjectId { get; set; }
  public string? DocumentName { get; set; }
  public string? DocumentType { get; set; }
  public string? FileName { get; set; }
  public string? CreatedDate { get; set; }
  public int OwnerId { get; set; }
}

internal sealed class StudentDocumentContentResponse
{
  public bool Success { get; set; }
  public StudentDocumentContentContract? Data { get; set; }
}

internal sealed class StudentDocumentContentContract
{
  public byte[]? Content { get; set; }
}

internal sealed class StudentCommunicationLogContract
{
  public int StudentId { get; set; }
  public string? ContactName { get; set; }
  public int? ContactId { get; set; }
  public string? RelationType { get; set; }
  public int EmployeeId { get; set; }
  public string? ContactedBy { get; set; }
  public string? ContactedOn { get; set; }
  public string? Direction { get; set; }
  public string? Reason { get; set; }
  public string? Outcome { get; set; }
  public string? Notes { get; set; }
}

internal sealed class PersonMedicalConditionContract
{
  public int PersonId { get; set; }
  public string? MedicalConditionName { get; set; }
  public string? MedicalConditionDescription { get; set; }
  public string? MedicalConditionTypeDescription { get; set; }
  public string? MedicalConditionRemark { get; set; }
  public string? InformationReceivedOn { get; set; }
}

internal sealed class PersonDietaryNeedContract
{
  public int PersonId { get; set; }
  public string? DietaryNeedDescription { get; set; }
  public string? DietaryNeedRemark { get; set; }
  public string? InformationReceivedOn { get; set; }
}

internal sealed class PersonDisabilityContract
{
  public int PersonId { get; set; }
  public string? DisabilityDescription { get; set; }
}

internal sealed class YearGroupSubjectStudentContract
{
  public int StudentId { get; set; }
  public string? ClassName { get; set; }
  public string? SubjectDescription { get; set; }
}

internal sealed class StaffContract
{
  public int StaffId { get; set; }
  public string? Title { get; set; }
  public string? PreferredFirstName { get; set; }
  public string? PreferredLastName { get; set; }
  public string? FirstName { get; set; }
  public string? LastName { get; set; }
  public string? WorkEmail { get; set; }
  public decimal? ExtensionNo { get; set; }
  public string? StaffCode { get; set; }
  public string? JobTitle { get; set; }
}

internal sealed class StaffAbsenceContract
{
  public int StaffAbsenceId { get; set; }
  public int EmployeeId { get; set; }
  public string? StaffAbsenceCodeDescription { get; set; }
  public string? Notes { get; set; }
  public decimal? Duration { get; set; }
  public string? StartDate { get; set; }
  public string? EndDate { get; set; }
}

internal sealed class DetentionContract
{
  public int DetentionId { get; set; }
  public int StudentId { get; set; }
  public string? DetentionTypeDescription { get; set; }
  public string? DetentionTypeName { get; set; }
  public string? DetentionStartDate { get; set; }
  public string? DetentionEndDate { get; set; }
  public int? EmployeeId { get; set; }
  public int? LocationId { get; set; }
  public string? Mark { get; set; }
  public string? IsDetentionScheduled { get; set; }
  public string? IsAuthorised { get; set; }
  public string? IsEscalated { get; set; }
  public string? PeriodDisplayName { get; set; }
  public int? EventRecordId { get; set; }
  public string? DetentionSource { get; set; }
}

internal sealed class ExclusionContract
{
  public int? StudentExclusionId { get; set; }
  public int? StudentId { get; set; }
  public string? ExclusionType { get; set; }
  public string? DateOfIncident { get; set; }
  public string? ExclusionStartDate { get; set; }
  public string? ExclusionEndDate { get; set; }
  public decimal? TotalNumberOfExcludedDays { get; set; }
  public string? ExclusionReason { get; set; }
  public string? MainExclusionReason { get; set; }
  public string? ExclusionDecisionMadeBy { get; set; }
  public string? Notes { get; set; }
  public bool? Cancelled { get; set; }
}

internal sealed class StaffLineManagerContract
{
  public int EmployeeId { get; set; }
  public int LineManagerEmployeeId { get; set; }
}

internal sealed class RoomCoverContract
{
  public int CoverId { get; set; }
  public string? CoverDate { get; set; }
  public string? PeriodName { get; set; }
  public string? CoverReasonDescription { get; set; }
  public string? CoveredActivity { get; set; }
  public string? CoveredRoomName { get; set; }
  public string? CoveringRoomName { get; set; }
}

internal sealed class StaffCoverContract
{
  public int CoverId { get; set; }
  public string? CoverDate { get; set; }
  public string? PeriodName { get; set; }
  public string? CoverReasonDescription { get; set; }
  public string? CoveredActivity { get; set; }
  public int CoveredEmployeeId { get; set; }
  public int? CoveringEmployeeId { get; set; }
  public string? StaffAbsenceType { get; set; }
  public string? CoverStatus { get; set; }
}

internal sealed class ParentalConsentContract
{
  public int StudentId { get; set; }
  public string? ParentalConsentTypeName { get; set; }
}

internal sealed class BehaviourTypeContract
{
  public int EventId { get; set; }
  public string? EventName { get; set; }
  public string? EventDescription { get; set; }
}

internal sealed class BehaviourOutcomeContract
{
  public int OutcomeId { get; set; }
  public string? OutcomeName { get; set; }
  public string? OutcomeDescription { get; set; }
}

internal class BehaviourEventContract
{
  public int EventRecordId { get; set; }
  public int StudentId { get; set; }
  public int EventId { get; set; }
  public int OwnerId { get; set; }
  public int? ClassId { get; set; }
  public int? LocationId { get; set; }
  public string? EventDate { get; set; }
  public int Adjustment { get; set; }
  public string? Comment { get; set; }
  public string? InternalComment { get; set; }
}

internal sealed class BehaviourEventPostContract : BehaviourEventContract
{
  public int SchoolId { get; set; }
}

internal sealed class BehaviourEventGetContract : BehaviourEventContract
{
  public bool Processed { get; set; }
  public string? ReviewedBy { get; set; }
}

internal sealed class BehaviourEventClassificationContract
{
  public int EventRecordId { get; set; }
  public string? ClassificationDescription { get; set; }
}

internal sealed class BehaviourEventOutcomeContract
{
  public int EventRecordId { get; set; }
  public string? OutcomeDescription { get; set; }
}

internal sealed class TimetableContract
{
  public int? StaffId { get; set; }
  public int? StudentId { get; set; }
  public string? ClassName { get; set; }
  public string? LocationName { get; set; }
  public string? WeekNumber { get; set { field = value; _hasWeekDayPeriod = false; } }
  public int? TimetableDay { get; set { field = value; _hasWeekDayPeriod = false; } }
  public string? PeriodName { get; set { field = value; _hasWeekDayPeriod = false; } }
  public string? TimetableEntry { get; set; }
  public string? PeriodStartDate { get; set; }

  private bool _hasWeekDayPeriod;
  [JsonIgnore]
  public string? WeekDayPeriod
  {
    get
    {
      if (_hasWeekDayPeriod) return field;
      field = int.TryParse(WeekNumber, out var week) && TimetableDay is int day && int.TryParse(PeriodName, out var period) ? $"W{week:00}:D{day:00}:{period:00}" : null;
      _hasWeekDayPeriod = true;
      return field;
    }
  }

  [JsonIgnore]
  public string? StaffCode { get; set; }

  public string? ClassStaffRoom
  {
    set
    {
      if (string.IsNullOrWhiteSpace(value)) return;
      var parts = value.Split('\n');
      if (parts.Length < 2) return;
      ClassName = string.IsNullOrWhiteSpace(parts[0]) ? null : parts[0].Trim();
      StaffCode = string.IsNullOrWhiteSpace(parts[1]) ? null : parts[1].Trim();
    }
  }
}

internal sealed class DepartmentContract
{
  public int DepartmentId { get; set; }
  public int? SubjectId { get; set; }
  public string? CollectionName { get; set; }
}

internal sealed class DepartmentTeacherContract
{
  public int DepartmentId { get; set; }
  public int PersonId { get; set; }
  public string? CollectionRoleTypeDescription { get; set; }
}

internal sealed class SubjectContract
{
  public int SubjectId { get; set; }
  public string? SubjectName { get; set; }
  public string? Abbreviation { get; set; }
}

internal sealed class AssessmentColumnContract
{
  public int? AssessmentTypeId { get; set; }
  public string? AssessmentTypeName { get; set; }
  public int? TermId { get; set; }
  public string? TermName { get; set; }
  public int? YearGroupId { get; set; }
  public string? YearGroupName { get; set; }
  public int? SubjectId { get; set; }
  public string? SubjectName { get; set; }
}

internal sealed class AssessmentResultContract
{
  public int StudentResultId { get; set; }
  public int StudentId { get; set; }
  public string? AssessmentTypeName { get; set; }
  public string? Result { get; set; }
  public string? EnteredDate { get; set; }
  public string? TermName { get; set; }
  public string? YearGroupName { get; set; }
  public string? SubjectName { get; set; }
  public string? IsGrade { get; set; }
}

internal sealed class AssessmentResultPostContract
{
  public int SchoolId { get; set; }
  [JsonPropertyName("studentResultID")]
  [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
  public int? StudentResultId { get; set; }
  [JsonPropertyName("studentID")]
  public int StudentId { get; set; }
  [JsonPropertyName("assessmentTypeID")]
  public int AssessmentTypeId { get; set; }
  [JsonPropertyName("termID")]
  public int TermId { get; set; }
  [JsonPropertyName("yearGroupID")]
  public int YearGroupId { get; set; }
  [JsonPropertyName("subjectID")]
  public int SubjectId { get; set; }
  public string? Result { get; set; }
  public string? ResultDate { get; set; }
  public int ModifiedBy { get; set; }
  public string? ModifiedDate { get; set; }
  // Include explicit defaults for Bromcom's save procedure.
  public string Notes { get; set; } = "";
  public string ForeColour { get; set; } = "";
  public string BackgroundColour { get; set; } = "";
  public bool IsProtected { get; set; }
}

internal sealed class CalendarContract
{
  public int CalendarId { get; set; }
  public string? StartDate { get; set; }
  public string? EndDate { get; set; }
}

internal sealed class StudentAttendanceByWeekContract
{
  public int StudentId { get; set; }
  public string? MonAM { get; set; }
  public string? MonPM { get; set; }
  public string? TueAM { get; set; }
  public string? TuePM { get; set; }
  public string? WedAM { get; set; }
  public string? WedPM { get; set; }
  public string? ThuAM { get; set; }
  public string? ThuPM { get; set; }
  public string? FriAM { get; set; }
  public string? FriPM { get; set; }
}

internal sealed class BasicAttendanceContract
{
  public int StudentId { get; set; }
  public string? CalendarStartDate { get; set; }
  public string? Mark { get; set; }
  public string? MarkSubCode { get; set; }
  public string? PeriodDisplayName { get; set; }
  public string? AttendanceComment { get; set; }
  public string? ModifiedBy { get; set; }
}

internal sealed class AttendancePostContract
{
  public int SchoolId { get; set; }
  public int StudentId { get; set; }
  public int CalendarId { get; set; }
  public string? AttendanceMark { get; set; }
  public int MinutesLate { get; set; }
  public string? AttendanceComment { get; set; }
  public int AttendanceTakenBy { get; set; }
  public string? AttendanceTakenDateTime { get; set; }
  public string? NatureOfActivity { get; set; }
}

internal sealed class ClubDetailsContract
{
  public int CollectionId { get; set; }
  public string? ClubName { get; set; }
  public string? ClubDescription { get; set; }
  public string? ClubStartDate { get; set; }
  public string? ClubEndDate { get; set; }
  public string? ClubTime { get; set; }
  public string? DayOfWeek { get; set; }
  public string? ClubLength { get; set; }
  public int? ReservedSpaces { get; set; }
  public int? MembershipLimit { get; set; }
  public string? WhenLiveOnMcas { get; set; }
  public string? ClubStaffFullName { get; set; }
  public string? ClubRoom { get; set; }
  public string? AssociatedGroupName { get; set; }
  public string? LiveOnMcasEndDate { get; set; }
  public bool IsWaitingListEnabledBoolen { get; set; }
  public bool IsTripBoolen { get; set; }
}

internal sealed class ClubStudentAttendanceContract
{
  public int StudentId { get; set; }
  public int ClubId { get; set; }
  public string? StudentClubMembershipStartDate { get; set; }
  public string? StudentClubMembershipEndDate { get; set; }
  public string? Mark { get; set; }
  public string? AttendanceDate { get; set; }
}

internal sealed class ExamSeasonContract
{
  public int? SeasonId { get; set; }
  public string? SeasonDescription { get; set; }
  public string? StartDate { get; set; }
  public string? EndDate { get; set; }
}

internal sealed class ExamSeriesContract
{
  public int? SeriesId { get; set; }
  public int? SeasonId { get; set; }
}

internal sealed class ExamBoardContract
{
  public int? BoardId { get; set; }
  public string? BoardShortName { get; set; }
}

internal sealed class ExamQualificationContract
{
  public int? ExamOptionId { get; set; }
  public int? BoardId { get; set; }
  public string? QualificationCode { get; set; }
  public string? QualificationBoardTitle { get; set; }
  public string? ExamLevelName { get; set; }
}

internal sealed class ExamOptionContract
{
  public int? ExamOptionId { get; set; }
  public int? QualificationId { get; set; }
  public int? SeriesId { get; set; }
  public int? BoardId { get; set; }
  public string? LevelName { get; set; }
  public string? ItemTypeDescription { get; set; }
  public string? ExamOptionCode { get; set; }
  public string? ExamOptionBoardTitle { get; set; }
  public string? QcaNumber { get; set; }
  public bool Submitted { get; set; }
  public decimal? ExamOptionFee { get; set; }
}

internal sealed class ExamEntryContract
{
  public int? CandidateEntryId { get; set; }
  public int? CandidateId { get; set; }
  public int? ExamOptionId { get; set; }
  public string? SubmissionFlag { get; set; }
}

internal sealed class ExamCandidateContract
{
  public int? CandidateId { get; set; }
  public int? PersonId { get; set; }
  public int? SeasonId { get; set; }
}
