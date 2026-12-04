using SuitKing;

internal static class StartupReadinessTests
{
    internal static async Task RunAsync()
    {
        var calls = 0;
        Check(await StartupReadiness.WaitAsync(() => { calls++; return true; }, TimeSpan.FromSeconds(60),
            TimeSpan.FromSeconds(1), CancellationToken.None) && calls == 1,
            "Already-loaded DR releases startup immediately");

        calls = 0;
        Check(await StartupReadiness.WaitAsync(() => ++calls == 3, TimeSpan.FromSeconds(1),
            TimeSpan.FromMilliseconds(1), CancellationToken.None) && calls == 3,
            "Startup observes new readiness snapshots while waiting");

        Check(!await StartupReadiness.WaitAsync(() => false, TimeSpan.Zero, TimeSpan.FromSeconds(1),
            CancellationToken.None), "Missing, disabled or failed DR releases startup at the deadline");

        Check(!await StartupReadiness.WaitAsync(() => false, TimeSpan.FromMilliseconds(20),
            TimeSpan.FromSeconds(60), CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(2)),
            "Deadline caps the delay even when the polling interval is longer than the remaining budget");

        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        calls = 0;
        try
        {
            await StartupReadiness.WaitAsync(() => { calls++; return true; }, TimeSpan.FromSeconds(60),
                TimeSpan.FromSeconds(1), cancelled.Token);
            throw new Exception("Cancelled startup unexpectedly continued");
        }
        catch (OperationCanceledException)
        {
            Check(calls == 0, "Unload before readiness cancels without querying or starting native initialization");
        }

        using var waiting = new CancellationTokenSource();
        var observed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var startup = StartupReadiness.WaitAsync(() => { observed.TrySetResult(); return false; },
            TimeSpan.FromSeconds(60), TimeSpan.FromSeconds(60), waiting.Token);
        await observed.Task;
        Check(!startup.IsCompleted, "Startup readiness wait yields without blocking the caller");
        waiting.Cancel();
        try
        {
            await startup;
            throw new Exception("Waiting startup ignored unload cancellation");
        }
        catch (OperationCanceledException)
        {
            Check(true, "Unload cancels an active wait without waiting for the polling interval");
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }
}
