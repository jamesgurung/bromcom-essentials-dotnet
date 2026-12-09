# Bromcom Essentials .NET SDK

Retrieve basic staff, student, class, photo, document, communication log, medical condition, dietary need, disability, club, detention, exclusion, department, attendance, cover, consent, behaviour, assessment, exam, and user defined field data from the [Bromcom Partner API](https://partner.bromcomcloud.com) in a .NET application.

> This repository is not affiliated with Bromcom.

## Usage

Register `SchoolBromcomClient` as a typed HTTP client, then retrieve it from a scope:

```csharp
using BromcomEssentials;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);
var applicationId = builder.Configuration["BromcomApplicationId"]!;
var applicationSecret = builder.Configuration["BromcomApplicationSecret"]!;
var schoolId = int.Parse(builder.Configuration["BromcomSchoolId"]!);
builder.Services.AddHttpClient<SchoolBromcomClient, SchoolBromcomClient>(httpClient =>
  new(applicationId, applicationSecret, schoolId, httpClient));

using var host = builder.Build();
using var scope = host.Services.CreateScope();
var client = scope.ServiceProvider.GetRequiredService<SchoolBromcomClient>();
var today = DateOnly.FromDateTime(DateTime.UtcNow);

var students = await client.GetStudentsAsync();
var staff = await client.GetStaffAsync();
var classes = await client.GetClassesAsync();
var photoIds = await client.GetPhotoIdsAsync();
var photo = photoIds.Count > 0 ? await client.GetPhotoAsync(photoIds[0].PhotoId) : null;
var documents = await client.GetStudentDocumentsAsync(startDate: today);
var documentContent = documents.Count > 0 ? await client.GetStudentDocumentContentAsync(documents[0].Id) : null;
var communicationLogs = await client.GetStudentCommunicationLogsAsync(startDate: today);
var medicalConditions = await client.GetMedicalConditionsAsync();
var dietaryNeeds = await client.GetDietaryNeedsAsync();
var disabilities = await client.GetDisabilitiesAsync();
var clubs = await client.GetClubsAsync();
var clubAttendances = await client.GetClubAttendancesAsync(today);
var staffAbsences = await client.GetStaffAbsencesAsync(today);
var detentions = await client.GetDetentionsAsync(today);
var exclusions = await client.GetExclusionsAsync(startDate: today);
var roomCovers = await client.GetRoomCoversAsync(today);
var staffCovers = await client.GetStaffCoversAsync(today);
var parentalConsents = await client.GetParentalConsentAsync();
var behaviourTypes = await client.GetBehaviourTypesAsync();
var behaviourOutcomes = await client.GetBehaviourOutcomesAsync();
var behaviourEvents = await client.GetBehaviourEventsAsync(today);
var departments = await client.GetDepartmentsAsync();
var columns = await client.GetColumnsAsync();
var results = await client.GetResultsAsync(2026, term: "Autumn", yearGroup: 7, gradesOnly: true);
var examSeasons = await client.GetExamSeasonsAsync(startDate: today);
var examUnits = await client.GetExamUnitsAsync(seasonIds: [.. examSeasons.Select(s => s.Id)], includeEntries: true);
var attendancePeriods = await client.GetAttendancePeriodsAsync(today, endDate: today);
var attendancesByWeek = await client.GetAttendancesByWeekAsync(today);
var attendances = await client.GetAttendancesAsync(today);
var udfData = await client.GetUdfDataAsync();
```

## Data model

### `Student`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `Forename` | `string?` |
| `Surname` | `string?` |
| `Gender` | `string?` |
| `DateOfBirth` | `DateOnly?` |
| `Email` | `string?` |
| `Upn` | `string?` |
| `ExamNumber` | `int?` |
| `AdmissionNumber` | `int?` |
| `EthnicCode` | `string?` |
| `SendStatusCode` | `string?` |
| `IsGiftedAndTalented` | `bool` |
| `IsFsmEver6` | `bool` |
| `IsEal` | `bool` |
| `IsLookedAfter` | `bool` |
| `IsPupilPremium` | `bool` |
| `EnrolmentStatus` | `string?` |
| `DateOfEntry` | `DateOnly` |
| `DateOfLeaving` | `DateOnly?` |
| `DualRegisteredWith` | `string?` |
| `Attendance` | `decimal?` |
| `YearGroup` | `int?` |
| `TutorGroup` | `string?` |
| `KS2Reading` | `string?` |
| `KS2Maths` | `string?` |
| `Contacts` | `IReadOnlyList<StudentContact>` |
| `Classes` | `IReadOnlyList<StudentClass>` |
| `Timetable` | `IReadOnlyList<StudentTimetableEntry>` |

#### `StudentContact`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `Title` | `string?` |
| `Forename` | `string?` |
| `Surname` | `string?` |
| `Telephones` | `IReadOnlyList<string>` |
| `Email` | `string?` |
| `Relationship` | `string?` |
| `Priority` | `int` |
| `Address` | `string?` |
| `IsAddressConfidential` | `bool` |
| `HasParentalResponsibility` | `bool` |

#### `StudentClass`

| Property | Type |
| --- | --- |
| `Name` | `string` |
| `Subject` | `string?` |

#### `StudentTimetableEntry`

| Property | Type |
| --- | --- |
| `Period` | `string?` |
| `Class` | `string?` |
| `Room` | `string?` |
| `TeacherCode` | `string?` |

### `Staff`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `Title` | `string?` |
| `Forename` | `string?` |
| `Surname` | `string?` |
| `Email` | `string?` |
| `TelephoneExtension` | `int?` |
| `StaffCode` | `string?` |
| `JobTitle` | `string?` |
| `LineManagerId` | `int?` |
| `Classes` | `IReadOnlyList<string>` |
| `Timetable` | `IReadOnlyList<StaffTimetableEntry>` |

#### `StaffTimetableEntry`

| Property | Type |
| --- | --- |
| `Period` | `string?` |
| `Class` | `string?` |
| `Room` | `string?` |

### `SchoolClass`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `Name` | `string?` |

### `PersonPhotoId`

| Property | Type |
| --- | --- |
| `PersonId` | `int` |
| `PhotoId` | `string` |

### `StudentDocument`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `StudentId` | `int` |
| `Name` | `string?` |
| `Type` | `string?` |
| `FileName` | `string?` |
| `CreatedDate` | `DateTime?` |
| `OwnerId` | `int` |

### `StudentCommunicationLog`

| Property | Type |
| --- | --- |
| `StudentId` | `int` |
| `ContactName` | `string?` |
| `ContactId` | `int?` |
| `RelationType` | `string?` |
| `StaffId` | `int` |
| `StaffName` | `string?` |
| `Timestamp` | `DateTime?` |
| `Direction` | `CommunicationLogDirection?` |
| `Message` | `string?` |
| `Outcome` | `string?` |
| `Notes` | `string?` |

#### `CommunicationLogDirection`

| Value |
| --- |
| `Outbound` |
| `Inbound` |

### `PersonMedicalCondition`

| Property | Type |
| --- | --- |
| `PersonId` | `int` |
| `Description` | `string?` |
| `Type` | `string?` |
| `Notes` | `string?` |
| `InformationReceivedOn` | `DateTime?` |

### `PersonDietaryNeed`

| Property | Type |
| --- | --- |
| `PersonId` | `int` |
| `Description` | `string?` |
| `Notes` | `string?` |
| `InformationReceivedOn` | `DateTime?` |

### `PersonDisability`

| Property | Type |
| --- | --- |
| `PersonId` | `int` |
| `Description` | `string?` |

### `Club`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `Name` | `string?` |
| `Description` | `string?` |
| `StartDate` | `DateOnly` |
| `EndDate` | `DateOnly?` |
| `Time` | `string?` |
| `DayOfWeek` | `DayOfWeek?` |
| `Length` | `int?` |
| `ReservedSpaces` | `int?` |
| `MembershipLimit` | `int?` |
| `McasLiveFrom` | `DateTime?` |
| `McasLiveUntil` | `DateTime?` |
| `StaffName` | `string?` |
| `Room` | `string?` |
| `AssociatedGroups` | `IReadOnlyList<string>` |
| `IsWaitingListEnabled` | `bool` |
| `IsTrip` | `bool` |

### `ClubStudentAttendance`

| Property | Type |
| --- | --- |
| `StudentId` | `int` |
| `ClubId` | `int` |
| `MembershipStartDate` | `DateOnly` |
| `MembershipEndDate` | `DateOnly?` |
| `Mark` | `string?` |
| `AttendanceDate` | `DateOnly?` |

### `StaffAbsence`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `EmployeeId` | `int` |
| `Type` | `string?` |
| `Notes` | `string?` |
| `Duration` | `decimal` |
| `Start` | `DateTime` |
| `End` | `DateTime?` |

### `Detention`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `StudentId` | `int` |
| `Type` | `string?` |
| `Description` | `string?` |
| `Start` | `DateTime` |
| `End` | `DateTime?` |
| `EmployeeId` | `int?` |
| `LocationId` | `int?` |
| `Mark` | `string?` |
| `IsScheduled` | `bool` |
| `IsAuthorised` | `bool` |
| `IsEscalated` | `bool` |
| `PeriodName` | `string?` |
| `EventRecordId` | `int?` |
| `Source` | `string?` |

### `Exclusion`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `StudentId` | `int` |
| `Type` | `string?` |
| `IncidentDate` | `DateOnly?` |
| `StartDate` | `DateOnly?` |
| `EndDate` | `DateOnly?` |
| `Days` | `decimal?` |
| `Reason` | `string?` |
| `DecisionMaker` | `string?` |
| `Notes` | `string?` |
| `IsCancelled` | `bool` |

### `RoomCover`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `Date` | `DateOnly` |
| `PeriodId` | `string?` |
| `Reason` | `string?` |
| `ClassName` | `string?` |
| `CoveredRoom` | `string?` |
| `CoveringRoom` | `string?` |

### `StaffCover`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `Date` | `DateOnly` |
| `PeriodId` | `string?` |
| `Reason` | `string?` |
| `ClassName` | `string?` |
| `CoveredStaffId` | `int` |
| `CoveringStaffId` | `int?` |
| `AbsenceType` | `string?` |
| `CoverStatus` | `string?` |

### `ParentalConsent`

| Property | Type |
| --- | --- |
| `StudentId` | `int` |
| `ConsentType` | `string?` |

### `BehaviourType`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `Code` | `string?` |
| `Name` | `string?` |

### `BehaviourOutcome`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `Code` | `string?` |
| `Name` | `string?` |

### `BehaviourEvent`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `StudentId` | `int` |
| `EventTypeId` | `int` |
| `StaffId` | `int` |
| `ClassId` | `int?` |
| `LocationId` | `int?` |
| `Date` | `DateTime` |
| `Points` | `int` |
| `IsProcessed` | `bool` |
| `ReviewedBy` | `string?` |
| `Comment` | `string?` |
| `InternalComment` | `string?` |
| `Classifications` | `IReadOnlyList<string>?` |
| `Outcomes` | `IReadOnlyList<string>?` |

### `BehaviourEventRequest`

| Property | Type |
| --- | --- |
| `Id` | `int?` |
| `StudentId` | `int` (required) |
| `EventTypeId` | `int` (required) |
| `StaffId` | `int` (required) |
| `ClassId` | `int?` |
| `LocationId` | `int?` |
| `Date` | `DateTime?` |
| `Points` | `int` |
| `Comment` | `string?` |
| `InternalComment` | `string?` |

### `Department`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `Name` | `string?` |
| `HeadOfDepartmentId` | `int?` |
| `LeaderIds` | `IReadOnlyList<int>` |
| `TeacherIds` | `IReadOnlyList<int>` |
| `Subjects` | `IReadOnlyList<Subject>` |

#### `Subject`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `Name` | `string?` |
| `Code` | `string?` |

### `AssessmentColumn`

| Property | Type |
| --- | --- |
| `Id` | `int?` |
| `Type` | `string` |
| `TermId` | `int?` |
| `Term` | `string?` |
| `YearGroupId` | `int?` |
| `YearGroup` | `int?` |
| `SubjectId` | `int?` |
| `Subject` | `string?` |

### `AssessmentResult`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `StudentId` | `int` |
| `Type` | `string` |
| `YearGroup` | `int?` |
| `Term` | `string?` |
| `Subject` | `string?` |
| `Result` | `string` |

### `AssessmentResultRequest`

| Property | Type |
| --- | --- |
| `Id` | `int?` |
| `StudentId` | `int` |
| `SubjectId` | `int` |
| `YearGroupId` | `int` |
| `TermId` | `int` |
| `AssessmentTypeId` | `int` |
| `Result` | `string` |
| `ModifiedBy` | `int` |

### `ExamSeason`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `Description` | `string?` |
| `StartDate` | `DateOnly` |
| `EndDate` | `DateOnly` |

### `ExamUnit`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `QualificationId` | `int?` |
| `SeasonId` | `int` |
| `QualificationCode` | `string?` |
| `QualificationTitle` | `string?` |
| `ExamBoard` | `string?` |
| `Level` | `string?` |
| `Description` | `string?` |
| `Code` | `string?` |
| `Title` | `string?` |
| `QcaNumber` | `string?` |
| `IsSubmitted` | `bool` |
| `Fee` | `decimal?` |
| `Entries` | `IReadOnlyList<ExamEntry>?` |

`Entries` is null by default. With `includeEntries: true`, each entry’s `StudentId` comes from the candidate’s `personID`. Entries without a matching candidate are skipped. A unit with no matching entries returns an empty list.

#### `ExamEntry`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `StudentId` | `int` |
| `Status` | `string?` |

### `AttendancePeriod`

| Property | Type |
| --- | --- |
| `Id` | `int` |
| `Start` | `DateTime` |
| `End` | `DateTime` |

### `StudentWeeklyAttendance`

| Property | Type |
| --- | --- |
| `StudentId` | `int` |
| `Attendances` | `IReadOnlyList<SessionAttendance>` |
| `Percentage` | `decimal` |

### `PeriodAttendance`

| Property | Type |
| --- | --- |
| `StudentId` | `int` |
| `Date` | `DateOnly` |
| `PeriodName` | `string` |
| `Code` | `string?` |
| `Comment` | `string?` |
| `ModifiedBy` | `string?` |
| `Category` | `AttendanceCategory` |

#### `SessionAttendance`

| Property | Type |
| --- | --- |
| `DayOfWeek` | `DayOfWeek` |
| `Session` | `SessionType` |
| `Code` | `string?` |
| `Category` | `AttendanceCategory` |

#### `SessionType`

| Value |
| --- |
| `AM` |
| `PM` |

#### `AttendanceCategory`

| Value |
| --- |
| `NotEntered` |
| `Present` |
| `ApprovedEducationalActivity` |
| `AuthorisedAbsence` |
| `UnauthorisedAbsence` |
| `NotPossibleAttendance` |
| `Invalid` |

### `UdfData`

| Property | Type |
| --- | --- |
| `EntityType` | `string?` |
| `Id` | `int` |
| `Type` | `string?` |
| `Value` | `string?` |

## Upstream API endpoints

* `POST /v2/AssessmentResults`
* `GET /v2/AssociationAssessmentColumns`
* `GET /v2/AssociationAssessmentResultsRaw`
* `POST /v2/Attendances`
* `GET /v2/BasicAttendance`
* `GET /v2/BehaviourEventRecordClassifications`
* `GET /v2/BehaviourEventRecords`
* `POST /v2/BehaviourEventRecords`
* `GET /v2/BehaviourEvents`
* `GET /v2/BehaviourOutcomes`
* `GET /v2/Boards`
* `GET /v2/Calendars`
* `GET /v2/Candidates`
* `GET /v2/Classes`
* `GET /v2/ClubDetails`
* `GET /v2/ClubStudentsAndAttendance`
* `GET /v2/Departments`
* `GET /v2/DepartmentTeachers`
* `GET /v2/Disabilities`
* `GET /v2/EventRecordOutcomes`
* `GET /v2/ExamEntries`
* `GET /v2/ExamOptions`
* `GET /v2/ExamQualifications`
* `GET /v2/People`
* `GET /v2/PersonCommunications`
* `GET /v2/PersonDietaryNeeds`
* `GET /v2/PersonMedicalConditions`
* `GET /v2/PersonPhotos`
* `GET /v2/RoomCovers`
* `GET /v2/Seasons`
* `GET /v2/Series`
* `GET /v2/Staff`
* `GET /v2/StaffAbsences`
* `GET /v2/StaffCovers`
* `GET /v2/StaffLineManagers`
* `GET /v2/StudentAttendanceByWeek`
* `GET /v2/StudentCommunicationLogs`
* `GET /v2/StudentContacts`
* `GET /v2/StudentDetentions`
* `GET /v2/StudentDocumentObject`
* `GET /v2/StudentDocumentObjects`
* `GET /v2/StudentExclusions`
* `GET /v2/StudentFlatView`
* `GET /v2/StudentImportedCtfAssessments`
* `GET /v2/StudentParentalConsent`
* `GET /v2/StudentTimetables`
* `GET /v2/Subjects`
* `GET /v2/Timetable`
* `GET /v2/UserDefinedFieldsData`
* `GET /v2/YearGroupSubjectStudents`
