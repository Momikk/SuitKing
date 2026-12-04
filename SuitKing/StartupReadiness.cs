using System.Diagnostics;

namespace SuitKing;

internal static class StartupReadiness
{
    // Poll a fresh public snapshot: unloaded/disabled/failed plugins must never become a hard dependency.
    internal static async Task<bool> WaitAsync(Func<bool> ready, TimeSpan timeout, TimeSpan pollInterval,
        CancellationToken cancellationToken)
    {
        var timer = Stopwatch.StartNew();
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (ready()) return true;
            var remaining = timeout - timer.Elapsed;
            if (remaining <= TimeSpan.Zero) return false;
            await Task.Delay(remaining < pollInterval ? remaining : pollInterval, cancellationToken);
        }
    }
}
