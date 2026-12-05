using System.Globalization;

namespace CriminalMinds.Api.Common;

internal static class QueryParsing
{
  public static int? Int(string? value, string key, Dictionary<string, string[]> errors)
  {
    if (string.IsNullOrWhiteSpace(value))
    {
      return null;
    }

    if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
    {
      return parsed;
    }

    errors[key] = [$"The value '{value}' is not valid."];

    return null;
  }

  public static double? Double(string? value, string key, Dictionary<string, string[]> errors)
  {
    if (string.IsNullOrWhiteSpace(value))
    {
      return null;
    }

    if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
    {
      return parsed;
    }

    errors[key] = [$"The value '{value}' is not valid."];

    return null;
  }

  public static DateOnly? Date(string? value, string key, Dictionary<string, string[]> errors)
  {
    if (string.IsNullOrWhiteSpace(value))
    {
      return null;
    }

    if (DateOnly.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
    {
      return parsed;
    }

    errors[key] = [$"The value '{value}' is not valid."];

    return null;
  }
}
