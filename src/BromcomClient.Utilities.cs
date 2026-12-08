using System.Globalization;
using System.Text.RegularExpressions;

namespace BromcomEssentials;

public partial class BromcomClient
{
  private static string BuildDefaultEntityFilter(string? dateFieldPrefix)
  {
    var today = DateOnly.FromDateTime(DateTime.UtcNow);
    return BuildOverlapEntityFilter($"{dateFieldPrefix}startDate", $"{dateFieldPrefix}endDate", today, today);
  }

  private static string BuildBasicAttendanceEntityFilter(DateOnly startDate, DateOnly endDate, IList<string>? periodNames, IList<int>? studentIds)
  {
    var filter = BuildDateRangeEntityFilter("calendarStartDate", startDate, endDate);
    if (periodNames is { Count: > 0 })
      filter += $" and ({string.Join(" or ", periodNames.Distinct().Select(name => $"periodDisplayName='{EscapeEntityFilterValue(name)}'"))})";

    return AppendStudentEntityFilter(filter, studentIds);
  }

  private static string AppendStudentEntityFilter(string entityFilter, IList<int>? studentIds, string fieldName = "studentID")
  {
    if (studentIds is not { Count: > 0 }) return entityFilter;
    var studentFilter = $"({string.Join(" or ", studentIds.Distinct().Select(id => $"{fieldName}={id.ToString(CultureInfo.InvariantCulture)}"))})";
    return entityFilter.Length == 0 ? studentFilter : $"{entityFilter} and {studentFilter}";
  }

  private static string BuildIdRangeFilter(string fieldName, IEnumerable<int> ids) =>
    FormattableString.Invariant($"{fieldName}>={ids.Min()} and {fieldName}<={ids.Max()}");

  private static string BuildDateRangeEntityFilter(string fieldName, DateOnly startDate, DateOnly endDate)
  {
    var filter = FormattableString.Invariant($"{fieldName}>='{startDate:yyyy-MM-dd}T00:00:00'");
    return AppendEndDateFilter(filter, fieldName, endDate);
  }

  private static string BuildOverlapEntityFilter(string startField, string endField, DateOnly startDate, DateOnly endDate)
  {
    var filter = FormattableString.Invariant($"({endField}>='{startDate:yyyy-MM-dd}T00:00:00' or isnull({endField},'')='')");
    return AppendEndDateFilter(filter, startField, endDate);
  }

  private static string AppendEndDateFilter(string filter, string fieldName, DateOnly endDate) =>
    endDate == DateOnly.MaxValue ? filter : FormattableString.Invariant($"{filter} and {fieldName}<'{endDate.AddDays(1):yyyy-MM-dd}T00:00:00'");

  private static string BuildAssessmentResultsEntityFilter(int? academicYearStart, string? term, int? yearGroup, bool gradesOnly)
  {
    var filters = new List<string>();
    if (academicYearStart is int year)
    {
      var start = new DateOnly(year, 9, 1);
      var endExclusive = new DateOnly(year + 1, 9, 1);
      filters.Add(FormattableString.Invariant($"enteredDate>='{start:yyyy-MM-dd}'"));
      filters.Add(FormattableString.Invariant($"enteredDate<'{endExclusive:yyyy-MM-dd}'"));
    }

    if (term is not null) filters.Add($"termName='{EscapeEntityFilterValue(term)}'");
    if (yearGroup is not null) filters.Add($"yearGroupName='{yearGroup.Value.ToString(CultureInfo.InvariantCulture)}'");
    if (gradesOnly) filters.Add("isGrade='True'");

    return string.Join(" and ", filters);
  }

  private static void ValidateDateRange(DateOnly startDate, DateOnly? endDate)
  {
    if (endDate is not null && endDate < startDate)
      throw new ArgumentOutOfRangeException(nameof(endDate), "End date cannot precede start date.");
  }

  private static string EscapeEntityFilterValue(string value) => value.Replace("'", "''", StringComparison.Ordinal);

  private static string? CleanString(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

  private static DateOnly? ParseDateOnly(string? value) => value is null || value.Length < 10
    ? null : (DateOnly.TryParseExact(value[..10], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null);

  private static DateTime? ParseDateTime(string? value) => value is null || value.Length < 19
    ? null : (DateTime.TryParseExact(value[..19], "yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var date) ? date : null);

  private static bool ParseBooleanFlag(string? value) => value?.Equals("yes", StringComparison.OrdinalIgnoreCase) ?? false;

  private static int? ParseNullableInt(string? value) => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;

  private static string? ParseEnrolmentStatus(string? statusCode) => statusCode switch
  {
    "C" => "Single Registration",
    "M" => "Main - Dual Registration",
    "S" => "Subsidiary - Dual Registration",
    "G" => "Guest",
    _ => null
  };

  private static string? CleanRoom(string? value)
  {
    var cleaned = CleanString(value);
    return (cleaned is null || string.Equals(cleaned, "UNKNOWN", StringComparison.OrdinalIgnoreCase) || string.Equals(cleaned, "DEFAULT", StringComparison.OrdinalIgnoreCase))
      ? null : cleaned;
  }

  private static string? CleanTutorGroup(string? value)
  {
    var cleaned = CleanString(value);
    return (cleaned is null || string.Equals(cleaned, "NoTutorGrp", StringComparison.OrdinalIgnoreCase)) ? null : cleaned;
  }

  private static string? CleanTelephone(string? value)
  {
    var cleaned = CleanString(value);
    if (cleaned is null) return null;
    var startsWithPlus = cleaned.StartsWith('+');
    var digitsOnly = new string(cleaned.Where(char.IsDigit).ToArray());
    if (digitsOnly.Length == 0) return null;
    return startsWithPlus ? $"+{digitsOnly}" : digitsOnly;
  }

  private static string? CleanClassName(string? value)
  {
    var cleaned = CleanString(value);
    return cleaned is null ? null : ClassNameYearSuffixRegex().Replace(cleaned, string.Empty);
  }

  [GeneratedRegex(@"\s+\(\d{2}/\d{2}\)$", RegexOptions.CultureInvariant)]
  private static partial Regex ClassNameYearSuffixRegex();
}
