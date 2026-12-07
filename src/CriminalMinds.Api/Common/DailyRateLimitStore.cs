namespace CriminalMinds.Api.Common;

internal sealed class DailyRateLimitStore
{
  private readonly Lock _gate = new();
  private readonly Dictionary<string, Window> _windows = new(StringComparer.Ordinal);

  public RateLimitResult Acquire(string key, int permitLimit, TimeSpan window, DateTimeOffset now)
  {
    lock (_gate)
    {
      if (_windows.TryGetValue(key, out var currentWindow) is false || now >= currentWindow.ResetAt)
      {
        currentWindow = new Window(now + window);
        _windows[key] = currentWindow;
      }

      if (currentWindow.Count >= permitLimit)
      {
        return new RateLimitResult(false, 0, currentWindow.ResetAt - now);
      }

      currentWindow.Count++;

      return new RateLimitResult(true, permitLimit - currentWindow.Count, currentWindow.ResetAt - now);
    }
  }

  private sealed class Window(DateTimeOffset resetAt)
  {
    public int Count { get; set; }

    public DateTimeOffset ResetAt { get; set; } = resetAt;
  }
}

internal readonly record struct RateLimitResult(bool IsAllowed, int Remaining, TimeSpan RetryAfter);
