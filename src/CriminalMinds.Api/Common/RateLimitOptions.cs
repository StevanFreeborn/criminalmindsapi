namespace CriminalMinds.Api.Common;

internal sealed class RateLimitOptions
{
  public const string SectionName = "RateLimiting";

  public bool Enabled { get; set; } = true;

  public int PermitLimit { get; set; } = 10_000;

  public int WindowSeconds { get; set; } = 86_400;
}
