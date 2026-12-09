using System.Diagnostics;

namespace BromcomEssentials;

/// <summary>A class configured in Bromcom.</summary>
[DebuggerDisplay("{Id}: {Name,nq}")]
public sealed class SchoolClass
{
  /// <summary>Gets the Bromcom class identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the class name.</summary>
  public string? Name { get; init; }
}

/// <summary>A user defined field value for an entity.</summary>
[DebuggerDisplay("{EntityType,nq} {Id}: {Type,nq} = {Value,nq}")]
public sealed class UdfData
{
  /// <summary>Gets the entity type.</summary>
  public string? EntityType { get; init; }
  /// <summary>Gets the Bromcom entity identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the user defined field type name.</summary>
  public string? Type { get; init; }
  /// <summary>Gets the user defined field value.</summary>
  public string? Value { get; init; }
}

/// <summary>Basic student details, contacts, KS2 results, classes, and timetable data.</summary>
[DebuggerDisplay("{Forename,nq} {Surname,nq} {TutorGroup,nq}")]
public sealed class Student
{
  /// <summary>Gets the Bromcom student identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the student's preferred or legal forename.</summary>
  public string? Forename { get; init; }
  /// <summary>Gets the student's preferred or legal surname.</summary>
  public string? Surname { get; init; }
  /// <summary>Gets the student's gender code.</summary>
  public string? Gender { get; init; }
  /// <summary>Gets the student's date of birth.</summary>
  public DateOnly? DateOfBirth { get; init; }
  /// <summary>Gets the student's email address.</summary>
  public string? Email { get; init; }
  /// <summary>Gets the student's unique pupil number.</summary>
  public string? Upn { get; init; }
  /// <summary>Gets the student's exam number.</summary>
  public int? ExamNumber { get; init; }
  /// <summary>Gets the student's admission number.</summary>
  public int? AdmissionNumber { get; init; }
  /// <summary>Gets the student's ethnicity code.</summary>
  public string? EthnicCode { get; init; }
  /// <summary>Gets the student's SEND status code.</summary>
  public string? SendStatusCode { get; init; }
  /// <summary>Gets whether the student is marked as gifted and talented.</summary>
  public bool IsGiftedAndTalented { get; init; }
  /// <summary>Gets whether the student is marked as ever 6 free school meals.</summary>
  public bool IsFsmEver6 { get; init; }
  /// <summary>Gets whether the student is marked as English as an additional language.</summary>
  public bool IsEal { get; init; }
  /// <summary>Gets whether the student is marked as looked after.</summary>
  public bool IsLookedAfter { get; init; }
  /// <summary>Gets whether the student is marked as pupil premium.</summary>
  public bool IsPupilPremium { get; init; }
  /// <summary>Gets the student's enrolment status.</summary>
  public string? EnrolmentStatus { get; init; }
  /// <summary>Gets the student's date of entry.</summary>
  public DateOnly DateOfEntry { get; init; }
  /// <summary>Gets the student's date of leaving.</summary>
  public DateOnly? DateOfLeaving { get; init; }
  /// <summary>Gets the school with which the student is dual registered.</summary>
  public string? DualRegisteredWith { get; init; }
  /// <summary>Gets the student's year group.</summary>
  public int? YearGroup { get; init; }
  /// <summary>Gets the student's tutor group.</summary>
  public string? TutorGroup { get; init; }
  /// <summary>Gets the student's present attendance percentage, when supplied by Bromcom.</summary>
  public decimal? Attendance { get; init; }
  /// <summary>Gets the student's imported KS2 reading result, when available.</summary>
  public string? KS2Reading { get; init; }
  /// <summary>Gets the student's imported KS2 maths result, when available.</summary>
  public string? KS2Maths { get; init; }
  /// <summary>Gets all contacts linked to the student, ordered by contact priority.</summary>
  public IReadOnlyList<StudentContact> Contacts { get; init; } = [];
  /// <summary>Gets the student's classes.</summary>
  public IReadOnlyList<StudentClass> Classes { get; init; } = [];
  /// <summary>Gets the student's timetable entries.</summary>
  public IReadOnlyList<StudentTimetableEntry> Timetable { get; init; } = [];
}

/// <summary>A person's identifier and encrypted photo identifier.</summary>
[DebuggerDisplay("{PersonId}: {PhotoId,nq}")]
public sealed class PersonPhotoId
{
  /// <summary>Gets the Bromcom person identifier.</summary>
  public int PersonId { get; init; }
  /// <summary>Gets the encrypted photo identifier.</summary>
  public required string PhotoId { get; init; }
}

/// <summary>A document linked to a student.</summary>
[DebuggerDisplay("{StudentId}: {Name,nq}")]
public sealed class StudentDocument
{
  /// <summary>Gets the Bromcom document object identifier used to download content.</summary>
  public int Id { get; init; }
  /// <summary>Gets the Bromcom student identifier.</summary>
  public int StudentId { get; init; }
  /// <summary>Gets the document name.</summary>
  public string? Name { get; init; }
  /// <summary>Gets the document type.</summary>
  public string? Type { get; init; }
  /// <summary>Gets the file name.</summary>
  public string? FileName { get; init; }
  /// <summary>Gets when the document was created.</summary>
  public DateTime? CreatedDate { get; init; }
  /// <summary>Gets the document owner identifier.</summary>
  public int OwnerId { get; init; }
}

/// <summary>A communication recorded for a student.</summary>
[DebuggerDisplay("{DebuggerText,nq}")]
public sealed class StudentCommunicationLog
{
  /// <summary>Gets the Bromcom student identifier.</summary>
  public int StudentId { get; init; }
  /// <summary>Gets the contact's name.</summary>
  public string? ContactName { get; init; }
  /// <summary>Gets the Bromcom contact identifier.</summary>
  public int? ContactId { get; init; }
  /// <summary>Gets the contact's relationship to the student.</summary>
  public string? RelationType { get; init; }
  /// <summary>Gets the Bromcom employee identifier.</summary>
  public int StaffId { get; init; }
  /// <summary>Gets the name of the staff member who handled the communication.</summary>
  public string? StaffName { get; init; }
  /// <summary>Gets when the communication took place.</summary>
  public DateTime? Timestamp { get; init; }
  /// <summary>Gets the direction of the communication, when recognised.</summary>
  public CommunicationLogDirection? Direction { get; init; }
  /// <summary>Gets the recorded reason for the communication.</summary>
  public string? Message { get; init; }
  /// <summary>Gets the outcome of the communication.</summary>
  public string? Outcome { get; init; }
  /// <summary>Gets the notes recorded for the communication.</summary>
  public string? Notes { get; init; }

  private string DebuggerText => FormattableString.Invariant($"{StudentId}: {Timestamp:yyyy-MM-dd HH:mm:ss} {Direction} {ContactName}");
}

/// <summary>The direction of a student communication.</summary>
public enum CommunicationLogDirection
{
  /// <summary>The school contacted someone.</summary>
  Outbound,
  /// <summary>Someone contacted the school.</summary>
  Inbound
}

/// <summary>A medical condition recorded for a person.</summary>
[DebuggerDisplay("{PersonId}: {Description,nq}")]
public sealed class PersonMedicalCondition
{
  /// <summary>Gets the Bromcom person identifier.</summary>
  public int PersonId { get; init; }
  /// <summary>Gets the medical condition description.</summary>
  public string? Description { get; init; }
  /// <summary>Gets the medical condition type description.</summary>
  public string? Type { get; init; }
  /// <summary>Gets the medical condition remarks.</summary>
  public string? Notes { get; init; }
  /// <summary>Gets when the medical condition information was received.</summary>
  public DateTime? InformationReceivedOn { get; init; }
}

/// <summary>A dietary need recorded for a person.</summary>
[DebuggerDisplay("{PersonId}: {Description,nq}")]
public sealed class PersonDietaryNeed
{
  /// <summary>Gets the Bromcom person identifier.</summary>
  public int PersonId { get; init; }
  /// <summary>Gets the dietary need description.</summary>
  public string? Description { get; init; }
  /// <summary>Gets the dietary need remarks.</summary>
  public string? Notes { get; init; }
  /// <summary>Gets when the dietary need information was received.</summary>
  public DateTime? InformationReceivedOn { get; init; }
}

/// <summary>A disability recorded for a person.</summary>
[DebuggerDisplay("{PersonId}: {Description,nq}")]
public sealed class PersonDisability
{
  /// <summary>Gets the Bromcom person identifier.</summary>
  public int PersonId { get; init; }
  /// <summary>Gets the disability description.</summary>
  public string? Description { get; init; }
}

/// <summary>Contact details and relationship for a person linked to a student.</summary>
[DebuggerDisplay("{Forename,nq} {Surname,nq} ({Relationship,nq})")]
public sealed class StudentContact
{
  /// <summary>Gets the contact's Bromcom person identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the contact's title.</summary>
  public string? Title { get; init; }
  /// <summary>Gets the contact's preferred or legal forename.</summary>
  public string? Forename { get; init; }
  /// <summary>Gets the contact's preferred or legal surname.</summary>
  public string? Surname { get; init; }
  /// <summary>Gets the contact's distinct telephone numbers in priority, mobile, home, and work order.</summary>
  public IReadOnlyList<string> Telephones { get; init; } = [];
  /// <summary>Gets the contact email address.</summary>
  public string? Email { get; init; }
  /// <summary>Gets the contact relationship to the student.</summary>
  public string? Relationship { get; init; }
  /// <summary>Gets the contact's priority for the student.</summary>
  public int Priority { get; init; }
  /// <summary>Gets the contact's home address.</summary>
  public string? Address { get; init; }
  /// <summary>Gets whether Bromcom marks the contact's home address as confidential.</summary>
  public bool IsAddressConfidential { get; init; }
  /// <summary>Gets whether the contact has parental responsibility for the student.</summary>
  public bool HasParentalResponsibility { get; init; }
}

/// <summary>A class associated with a student.</summary>
[DebuggerDisplay("{Name,nq} ({Subject,nq})")]
public sealed class StudentClass
{
  /// <summary>Gets the class name.</summary>
  public required string Name { get; init; }
  /// <summary>Gets the class subject.</summary>
  public string? Subject { get; init; }
}

/// <summary>A student timetable entry.</summary>
[DebuggerDisplay("{Period,nq}: {Class,nq}")]
public sealed class StudentTimetableEntry
{
  /// <summary>Gets the timetable period identifier.</summary>
  public string? Period { get; init; }
  /// <summary>Gets the class name.</summary>
  public string? Class { get; init; }
  /// <summary>Gets the room name.</summary>
  public string? Room { get; init; }
  /// <summary>Gets the teacher code.</summary>
  public string? TeacherCode { get; init; }
}

/// <summary>A club that is active at the school.</summary>
[DebuggerDisplay("{Name,nq}")]
public sealed class Club
{
  /// <summary>Gets the Bromcom club identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the club name.</summary>
  public string? Name { get; init; }
  /// <summary>Gets the club description.</summary>
  public string? Description { get; init; }
  /// <summary>Gets the club start date.</summary>
  public DateOnly StartDate { get; init; }
  /// <summary>Gets the club end date.</summary>
  public DateOnly? EndDate { get; init; }
  /// <summary>Gets the club time as supplied by Bromcom.</summary>
  public string? Time { get; init; }
  /// <summary>Gets the club day of the week.</summary>
  public DayOfWeek? DayOfWeek { get; init; }
  /// <summary>Gets the club length.</summary>
  public int? Length { get; init; }
  /// <summary>Gets the number of reserved spaces.</summary>
  public int? ReservedSpaces { get; init; }
  /// <summary>Gets the club membership limit.</summary>
  public int? MembershipLimit { get; init; }
  /// <summary>Gets when the club becomes visible in MCAS.</summary>
  public DateTime? McasLiveFrom { get; init; }
  /// <summary>Gets when the club stops being visible in MCAS.</summary>
  public DateTime? McasLiveUntil { get; init; }
  /// <summary>Gets the full name of the staff member associated with the club.</summary>
  public string? StaffName { get; init; }
  /// <summary>Gets the club room.</summary>
  public string? Room { get; init; }
  /// <summary>Gets the groups associated with the club.</summary>
  public IReadOnlyList<string> AssociatedGroups { get; init; } = [];
  /// <summary>Gets whether the club waiting list is enabled.</summary>
  public bool IsWaitingListEnabled { get; init; }
  /// <summary>Gets whether the club is a trip.</summary>
  public bool IsTrip { get; init; }
}

/// <summary>A student's club membership and attendance record.</summary>
[DebuggerDisplay("{ClubId}: {StudentId} {AttendanceDate}")]
public sealed class ClubStudentAttendance
{
  /// <summary>Gets the Bromcom student identifier.</summary>
  public int StudentId { get; init; }
  /// <summary>Gets the Bromcom club identifier.</summary>
  public int ClubId { get; init; }
  /// <summary>Gets the student's club membership start date.</summary>
  public DateOnly MembershipStartDate { get; init; }
  /// <summary>Gets the student's club membership end date.</summary>
  public DateOnly? MembershipEndDate { get; init; }
  /// <summary>Gets the club attendance mark.</summary>
  public string? Mark { get; init; }
  /// <summary>Gets the club attendance date.</summary>
  public DateOnly? AttendanceDate { get; init; }
}

/// <summary>An attendance period in the school calendar.</summary>
[DebuggerDisplay("{Id}: {Start} - {End}")]
public sealed class AttendancePeriod
{
  /// <summary>Gets the Bromcom calendar identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the period start date and time.</summary>
  public DateTime Start { get; init; }
  /// <summary>Gets the period end date and time.</summary>
  public DateTime End { get; init; }
}

/// <summary>Weekly attendance marks and calculated attendance percentage for a student.</summary>
[DebuggerDisplay("{StudentId}: {Percentage}%")]
public sealed class StudentWeeklyAttendance
{
  /// <summary>Gets the Bromcom student identifier.</summary>
  public int StudentId { get; init; }
  /// <summary>Gets the morning and afternoon session attendance marks for the week.</summary>
  public IReadOnlyList<SessionAttendance> Attendances { get; init; } = [];
  /// <summary>Gets the calculated percentage of present sessions.</summary>
  public decimal Percentage { get; init; }
}

/// <summary>Attendance for a single timetable period.</summary>
[DebuggerDisplay("{StudentId}: {Date} {PeriodName,nq} {Code,nq}")]
public sealed class PeriodAttendance
{
  /// <summary>Gets the Bromcom student identifier.</summary>
  public int StudentId { get; init; }
  /// <summary>Gets the attendance date.</summary>
  public DateOnly Date { get; init; }
  /// <summary>Gets the period display name.</summary>
  public required string PeriodName { get; init; }
  /// <summary>Gets the attendance mark code.</summary>
  public string? Code { get; init; }
  /// <summary>Gets the attendance comment.</summary>
  public string? Comment { get; init; }
  /// <summary>Gets who modified the attendance mark.</summary>
  public string? ModifiedBy { get; init; }
  /// <summary>Gets the attendance category inferred from the mark code.</summary>
  public AttendanceCategory Category { get; init; }
}

/// <summary>Attendance for a morning or afternoon session.</summary>
[DebuggerDisplay("{DayOfWeek} {Session}: {Code,nq}")]
public sealed class SessionAttendance
{
  /// <summary>Gets the day of the week.</summary>
  public DayOfWeek DayOfWeek { get; init; }
  /// <summary>Gets the session type.</summary>
  public SessionType Session { get; init; }
  /// <summary>Gets the attendance mark code.</summary>
  public string? Code { get; init; }
  /// <summary>Gets the attendance category inferred from the mark code.</summary>
  public AttendanceCategory Category { get; init; }
}

/// <summary>School session within a day.</summary>
public enum SessionType
{
  /// <summary>Morning session.</summary>
  AM,
  /// <summary>Afternoon session.</summary>
  PM
}

/// <summary>Normalised attendance category inferred from a Bromcom attendance mark.</summary>
public enum AttendanceCategory
{
  /// <summary>No attendance mark has been entered.</summary>
  NotEntered,
  /// <summary>The mark counts as present.</summary>
  Present,
  /// <summary>The mark counts as an approved educational activity.</summary>
  ApprovedEducationalActivity,
  /// <summary>The mark counts as an authorised absence.</summary>
  AuthorisedAbsence,
  /// <summary>The mark counts as an unauthorised absence.</summary>
  UnauthorisedAbsence,
  /// <summary>The mark indicates attendance was not possible.</summary>
  NotPossibleAttendance,
  /// <summary>The mark is not recognised by this SDK.</summary>
  Invalid
}

/// <summary>Basic staff details, classes, and timetable data.</summary>
[DebuggerDisplay("{Forename,nq} {Surname,nq}")]
public sealed class Staff
{
  /// <summary>Gets the Bromcom staff identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the staff member title.</summary>
  public string? Title { get; init; }
  /// <summary>Gets the staff member's preferred or legal forename.</summary>
  public string? Forename { get; init; }
  /// <summary>Gets the staff member's preferred or legal surname.</summary>
  public string? Surname { get; init; }
  /// <summary>Gets the staff member email address.</summary>
  public string? Email { get; init; }
  /// <summary>Gets the staff member telephone extension.</summary>
  public int? TelephoneExtension { get; init; }
  /// <summary>Gets the staff code.</summary>
  public string? StaffCode { get; init; }
  /// <summary>Gets the staff member job title.</summary>
  public string? JobTitle { get; init; }
  /// <summary>Gets the staff identifier for the line manager.</summary>
  public int? LineManagerId { get; init; }
  /// <summary>Gets class names associated with the staff member.</summary>
  public IReadOnlyList<string> Classes { get; init; } = [];
  /// <summary>Gets timetable entries for the staff member.</summary>
  public IReadOnlyList<StaffTimetableEntry> Timetable { get; init; } = [];
}

/// <summary>A staff timetable entry.</summary>
[DebuggerDisplay("{Period,nq}: {Class,nq}")]
public sealed class StaffTimetableEntry
{
  /// <summary>Gets the timetable period identifier.</summary>
  public string? Period { get; init; }
  /// <summary>Gets the class name.</summary>
  public string? Class { get; init; }
  /// <summary>Gets the room name.</summary>
  public string? Room { get; init; }
}

/// <summary>A staff absence in a date range.</summary>
[DebuggerDisplay("{EmployeeId}: {Start}")]
public sealed class StaffAbsence
{
  /// <summary>Gets the Bromcom staff absence identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the Bromcom employee identifier.</summary>
  public int EmployeeId { get; init; }
  /// <summary>Gets the absence type.</summary>
  public string? Type { get; init; }
  /// <summary>Gets the absence notes.</summary>
  public string? Notes { get; init; }
  /// <summary>Gets the absence duration.</summary>
  public decimal Duration { get; init; }
  /// <summary>Gets the absence start date and time.</summary>
  public DateTime Start { get; init; }
  /// <summary>Gets the absence end date and time.</summary>
  public DateTime? End { get; init; }
}

/// <summary>A detention assigned to a student.</summary>
[DebuggerDisplay("{StudentId}: {Start} {Type,nq}")]
public sealed class Detention
{
  /// <summary>Gets the Bromcom detention identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the Bromcom student identifier.</summary>
  public int StudentId { get; init; }
  /// <summary>Gets the detention type name.</summary>
  public string? Type { get; init; }
  /// <summary>Gets the detention type description.</summary>
  public string? Description { get; init; }
  /// <summary>Gets the scheduled start date and time.</summary>
  public DateTime Start { get; init; }
  /// <summary>Gets the scheduled end date and time.</summary>
  public DateTime? End { get; init; }
  /// <summary>Gets the employee identifier associated with the detention.</summary>
  public int? EmployeeId { get; init; }
  /// <summary>Gets the location identifier associated with the detention.</summary>
  public int? LocationId { get; init; }
  /// <summary>Gets the detention mark.</summary>
  public string? Mark { get; init; }
  /// <summary>Gets whether the detention has been scheduled.</summary>
  public bool IsScheduled { get; init; }
  /// <summary>Gets whether the detention is authorised.</summary>
  public bool IsAuthorised { get; init; }
  /// <summary>Gets whether the detention has been escalated.</summary>
  public bool IsEscalated { get; init; }
  /// <summary>Gets the period display name.</summary>
  public string? PeriodName { get; init; }
  /// <summary>Gets the associated behaviour event record identifier.</summary>
  public int? EventRecordId { get; init; }
  /// <summary>Gets the source of the detention.</summary>
  public string? Source { get; init; }
}

/// <summary>An exclusion recorded for a student.</summary>
[DebuggerDisplay("{StudentId}: {StartDate} {Type,nq}")]
public sealed class Exclusion
{
  /// <summary>Gets the Bromcom exclusion identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the Bromcom student identifier.</summary>
  public int StudentId { get; init; }
  /// <summary>Gets the exclusion type.</summary>
  public string? Type { get; init; }
  /// <summary>Gets the date of the incident.</summary>
  public DateOnly? IncidentDate { get; init; }
  /// <summary>Gets the exclusion start date.</summary>
  public DateOnly? StartDate { get; init; }
  /// <summary>Gets the exclusion end date.</summary>
  public DateOnly? EndDate { get; init; }
  /// <summary>Gets the number of excluded days, including partial days.</summary>
  public decimal? Days { get; init; }
  /// <summary>Gets the reason for the exclusion.</summary>
  public string? Reason { get; init; }
  /// <summary>Gets the person who made the exclusion decision.</summary>
  public string? DecisionMaker { get; init; }
  /// <summary>Gets the exclusion notes.</summary>
  public string? Notes { get; init; }
  /// <summary>Gets whether the exclusion has been cancelled.</summary>
  public bool IsCancelled { get; init; }
}

/// <summary>A room cover arrangement in a date range.</summary>
[DebuggerDisplay("{Date} {PeriodId,nq}: {ClassName,nq} {CoveredRoom,nq} -> {CoveringRoom,nq}")]
public sealed class RoomCover
{
  /// <summary>Gets the Bromcom cover identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the cover date.</summary>
  public DateOnly Date { get; init; }
  /// <summary>Gets the covered period identifier.</summary>
  public string? PeriodId { get; init; }
  /// <summary>Gets the cover reason.</summary>
  public string? Reason { get; init; }
  /// <summary>Gets the covered class name.</summary>
  public string? ClassName { get; init; }
  /// <summary>Gets the covered room name.</summary>
  public string? CoveredRoom { get; init; }
  /// <summary>Gets the covering room name.</summary>
  public string? CoveringRoom { get; init; }
}

/// <summary>A staff cover arrangement in a date range.</summary>
[DebuggerDisplay("{Date} {PeriodId,nq}: {ClassName,nq} {CoveredStaffId} -> {CoveringStaffId}")]
public sealed class StaffCover
{
  /// <summary>Gets the Bromcom cover identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the cover date.</summary>
  public DateOnly Date { get; init; }
  /// <summary>Gets the covered period identifier.</summary>
  public string? PeriodId { get; init; }
  /// <summary>Gets the cover reason.</summary>
  public string? Reason { get; init; }
  /// <summary>Gets the covered class name.</summary>
  public string? ClassName { get; init; }
  /// <summary>Gets the covered staff identifier.</summary>
  public int CoveredStaffId { get; init; }
  /// <summary>Gets the covering staff identifier.</summary>
  public int? CoveringStaffId { get; init; }
  /// <summary>Gets the staff absence type associated with the cover.</summary>
  public string? AbsenceType { get; init; }
  /// <summary>Gets the cover status.</summary>
  public string? CoverStatus { get; init; }
}

/// <summary>A granted parental consent record for a student.</summary>
[DebuggerDisplay("{StudentId}: {ConsentType,nq}")]
public sealed class ParentalConsent
{
  /// <summary>Gets the Bromcom student identifier.</summary>
  public int StudentId { get; init; }
  /// <summary>Gets the parental consent type.</summary>
  public string? ConsentType { get; init; }
}

/// <summary>A behaviour event type configured in Bromcom.</summary>
[DebuggerDisplay("{Code,nq}: {Name,nq}")]
public sealed class BehaviourType
{
  /// <summary>Gets the Bromcom behaviour event type identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the behaviour event type code.</summary>
  public string? Code { get; init; }
  /// <summary>Gets the behaviour event type name.</summary>
  public string? Name { get; init; }
}

/// <summary>A behaviour outcome configured in Bromcom.</summary>
[DebuggerDisplay("{Code,nq}: {Name,nq}")]
public sealed class BehaviourOutcome
{
  /// <summary>Gets the Bromcom behaviour outcome identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the behaviour outcome code.</summary>
  public string? Code { get; init; }
  /// <summary>Gets the behaviour outcome name.</summary>
  public string? Name { get; init; }
}

/// <summary>A behaviour event record.</summary>
[DebuggerDisplay("{Id}")]
public sealed class BehaviourEvent
{
  /// <summary>Gets the Bromcom behaviour event record identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the Bromcom student identifier.</summary>
  public int StudentId { get; init; }
  /// <summary>Gets the behaviour event type identifier.</summary>
  public int EventTypeId { get; init; }
  /// <summary>Gets the staff identifier for the event owner.</summary>
  public int StaffId { get; init; }
  /// <summary>Gets the class identifier associated with the event.</summary>
  public int? ClassId { get; init; }
  /// <summary>Gets the location identifier associated with the event.</summary>
  public int? LocationId { get; init; }
  /// <summary>Gets the event date and time.</summary>
  public DateTime Date { get; init; }
  /// <summary>Gets the behaviour points adjustment.</summary>
  public int Points { get; init; }
  /// <summary>Gets whether the behaviour event has been processed.</summary>
  public bool IsProcessed { get; init; }
  /// <summary>Gets who reviewed the behaviour event.</summary>
  public string? ReviewedBy { get; init; }
  /// <summary>Gets the external event comment.</summary>
  public string? Comment { get; init; }
  /// <summary>Gets the internal event comment.</summary>
  public string? InternalComment { get; init; }
  /// <summary>Gets classification descriptions, or null when not requested. Empty when none are available.</summary>
  public IReadOnlyList<string>? Classifications { get; init; }
  /// <summary>Gets outcome descriptions, or null when not requested. Empty when none are available.</summary>
  public IReadOnlyList<string>? Outcomes { get; init; }
}

/// <summary>A behaviour event to create or update.</summary>
[DebuggerDisplay("{StudentId}: {EventTypeId}")]
public sealed class BehaviourEventRequest
{
  /// <summary>The existing behaviour event record identifier, or null to create a new event.</summary>
  public int? Id { get; set; }
  /// <summary>The Bromcom student identifier.</summary>
  public required int StudentId { get; set; }
  /// <summary>The behaviour event type identifier.</summary>
  public required int EventTypeId { get; set; }
  /// <summary>The staff identifier for the event owner.</summary>
  public required int StaffId { get; set; }
  /// <summary>The class identifier associated with the event.</summary>
  public int? ClassId { get; set; }
  /// <summary>The location identifier associated with the event.</summary>
  public int? LocationId { get; set; }
  /// <summary>The event date and time, or null to use the current UTC instant.</summary>
  public DateTime? Date { get; set; }
  /// <summary>The behaviour points adjustment. Defaults to zero.</summary>
  public int Points { get; set; }
  /// <summary>The external event comment.</summary>
  public string? Comment { get; set; }
  /// <summary>The internal event comment.</summary>
  public string? InternalComment { get; set; }
}

/// <summary>A department with subjects and staff membership.</summary>
[DebuggerDisplay("{Name,nq}")]
public sealed class Department
{
  /// <summary>Gets the Bromcom department identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the department name.</summary>
  public string? Name { get; init; }
  /// <summary>Gets the staff identifier for the head of department.</summary>
  public int? HeadOfDepartmentId { get; init; }
  /// <summary>Gets staff identifiers for department leaders.</summary>
  public IReadOnlyList<int> LeaderIds { get; init; } = [];
  /// <summary>Gets staff identifiers for department teachers.</summary>
  public IReadOnlyList<int> TeacherIds { get; init; } = [];
  /// <summary>Gets subjects associated with the department.</summary>
  public IReadOnlyList<Subject> Subjects { get; init; } = [];
}

/// <summary>A subject associated with a department.</summary>
[DebuggerDisplay("{Name,nq}")]
public sealed class Subject
{
  /// <summary>Gets the Bromcom subject identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the subject name.</summary>
  public string? Name { get; init; }
  /// <summary>Gets the subject code.</summary>
  public string? Code { get; init; }
}

/// <summary>An assessment column.</summary>
[DebuggerDisplay("{Type,nq} {Subject,nq}")]
public sealed class AssessmentColumn
{
  /// <summary>Gets the Bromcom assessment type identifier.</summary>
  public int? Id { get; init; }
  /// <summary>Gets the assessment type.</summary>
  public required string Type { get; init; }
  /// <summary>Gets the Bromcom term identifier.</summary>
  public int? TermId { get; init; }
  /// <summary>Gets the term associated with the assessment column.</summary>
  public string? Term { get; init; }
  /// <summary>Gets the Bromcom year group identifier.</summary>
  public int? YearGroupId { get; init; }
  /// <summary>Gets the year group associated with the assessment column.</summary>
  public int? YearGroup { get; init; }
  /// <summary>Gets the Bromcom subject identifier.</summary>
  public int? SubjectId { get; init; }
  /// <summary>Gets the subject associated with the assessment column.</summary>
  public string? Subject { get; init; }
}

/// <summary>An assessment result for a student.</summary>
[DebuggerDisplay("{StudentId}: {Type,nq} {Subject,nq} = {Result,nq}")]
public sealed class AssessmentResult
{
  /// <summary>Gets the Bromcom student result identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the Bromcom student identifier.</summary>
  public int StudentId { get; init; }
  /// <summary>Gets the assessment type.</summary>
  public required string Type { get; init; }
  /// <summary>Gets the year group associated with the result.</summary>
  public int? YearGroup { get; init; }
  /// <summary>Gets the term associated with the result.</summary>
  public string? Term { get; init; }
  /// <summary>Gets the subject associated with the result.</summary>
  public string? Subject { get; init; }
  /// <summary>Gets the assessment result value.</summary>
  public required string Result { get; init; }
}

/// <summary>An assessment result to create or update.</summary>
[DebuggerDisplay("{StudentId}: {AssessmentTypeId} = {Result,nq}")]
public sealed class AssessmentResultRequest
{
  /// <summary>The existing student result identifier, or null to create a new result.</summary>
  public int? Id { get; set; }
  /// <summary>The Bromcom student identifier.</summary>
  public required int StudentId { get; set; }
  /// <summary>The Bromcom subject identifier.</summary>
  public required int SubjectId { get; set; }
  /// <summary>The Bromcom year group identifier.</summary>
  public required int YearGroupId { get; set; }
  /// <summary>The Bromcom term identifier.</summary>
  public required int TermId { get; set; }
  /// <summary>The Bromcom assessment type identifier.</summary>
  public required int AssessmentTypeId { get; set; }
  /// <summary>The non-blank assessment result value.</summary>
  public required string Result { get; set; }
  /// <summary>The Bromcom identifier of the person modifying the result.</summary>
  public required int ModifiedBy { get; set; }
}

/// <summary>An exam season.</summary>
[DebuggerDisplay("{Description,nq}")]
public sealed class ExamSeason
{
  /// <summary>Gets the Bromcom exam season identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the season description.</summary>
  public string? Description { get; init; }
  /// <summary>Gets the season start date.</summary>
  public DateOnly StartDate { get; init; }
  /// <summary>Gets the season end date.</summary>
  public DateOnly EndDate { get; init; }
}

/// <summary>An exam option with its season and qualification details.</summary>
[DebuggerDisplay("{Code,nq} {Title,nq}")]
public sealed class ExamUnit
{
  /// <summary>Gets the Bromcom exam option identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the Bromcom qualification identifier.</summary>
  public int? QualificationId { get; init; }
  /// <summary>Gets the Bromcom exam season identifier.</summary>
  public int SeasonId { get; init; }
  /// <summary>Gets the qualification code.</summary>
  public string? QualificationCode { get; init; }
  /// <summary>Gets the exam board's title for the qualification.</summary>
  public string? QualificationTitle { get; init; }
  /// <summary>Gets the exam board's short name.</summary>
  public string? ExamBoard { get; init; }
  /// <summary>Gets the exam level name.</summary>
  public string? Level { get; init; }
  /// <summary>Gets the item type description.</summary>
  public string? Description { get; init; }
  /// <summary>Gets the exam option code.</summary>
  public string? Code { get; init; }
  /// <summary>Gets the exam board's title for the option.</summary>
  public string? Title { get; init; }
  /// <summary>Gets the QCA number.</summary>
  public string? QcaNumber { get; init; }
  /// <summary>Gets whether the option has been submitted.</summary>
  public bool IsSubmitted { get; init; }
  /// <summary>Gets the exam option fee.</summary>
  public decimal? Fee { get; init; }
  /// <summary>Gets candidate entries, or null when omitted. Empty when none are available.</summary>
  public IReadOnlyList<ExamEntry>? Entries { get; init; }
}

/// <summary>A student's entry for an exam option.</summary>
[DebuggerDisplay("{StudentId}: {Status,nq}")]
public sealed class ExamEntry
{
  /// <summary>Gets the Bromcom candidate entry identifier.</summary>
  public int Id { get; init; }
  /// <summary>Gets the Bromcom student identifier.</summary>
  public int StudentId { get; init; }
  /// <summary>Gets the submission flag for the entry.</summary>
  public string? Status { get; init; }
}
