using System.Diagnostics;

namespace SuitKing;

internal static class StartupReadiness
{
    internal static bool IsDailyRoutinesReady(bool loaded, IEnumerable<string> commands)
        => loaded && commands.Contains("/pdr", StringComparer.Ordinal);

    internal static CancellationTokenSource CreateInitializationCancellation(bool coldStart, CancellationToken loadToken)
    {
        loadToken.ThrowIfCancellationRequested();
        // Boot LoadAsync returns before this task ends. The loader's own 60s token may still expire later.
        return coldStart ? new CancellationTokenSource() : CancellationTokenSource.CreateLinkedTokenSource(loadToken);
    }

    internal static Task<bool> WaitAsync(Func<bool> ready, TimeSpan timeout, TimeSpan pollInterval,
        CancellationToken cancellationToken)
    {
        var timer = Stopwatch.StartNew();
        return WaitAsync(ready, timeout, pollInterval, cancellationToken, () => timer.Elapsed,
            (delay, token) => Task.Delay(delay, token));
    }

    // The injected monotonic clock/delay lets regression tests exercise the full 60s window without wall-clock sleeps.
    internal static async Task<bool> WaitAsync(Func<bool> ready, TimeSpan timeout, TimeSpan pollInterval,
        CancellationToken cancellationToken, Func<TimeSpan> elapsed, Func<TimeSpan, CancellationToken, Task> delay)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (ready()) return true;
        while (true)
        {
            var remaining = timeout - elapsed();
            if (remaining <= TimeSpan.Zero) return false;
            await delay(remaining < pollInterval ? remaining : pollInterval, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            if (elapsed() >= timeout) return false;
            if (ready()) return true;
        }
    }
}
