using SuitKing;

internal static class StartupReadinessTests
{
    internal static async Task RunAsync()
    {
        Check(!StartupReadiness.IsDailyRoutinesReady(true, []), "DR IsLoaded without /pdr does not release startup");
        Check(!StartupReadiness.IsDailyRoutinesReady(false, ["/pdr"]), "A registered /pdr without DR loaded does not release startup");
        Check(!StartupReadiness.IsDailyRoutinesReady(true, ["/pdr-extra", "/other/pdr", "/pdr options"]),
            "Command substrings never release startup");
        Check(!StartupReadiness.IsDailyRoutinesReady(true, new HashSet<string>(StringComparer.OrdinalIgnoreCase) {"/PDR"}),
            "Readiness requires the exact ordinal /pdr key even with a case-insensitive registry");
        Check(StartupReadiness.IsDailyRoutinesReady(true, ["/pdr"]), "Loaded DR plus exact /pdr releases startup");

        await CheckLifetimeAndDeadlineAsync();
        var calls = 0;
        Check(await StartupReadiness.WaitAsync(() => { calls++; return true; }, TimeSpan.FromSeconds(60),
            TimeSpan.FromSeconds(1), CancellationToken.None) && calls == 1,
            "An already-ready startup gate releases immediately");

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

    private static async Task CheckLifetimeAndDeadlineAsync()
    {
        using var loader = new CancellationTokenSource();
        using var lifetime = StartupReadiness.CreateInitializationCancellation(true, loader.Token);
        using var manual = StartupReadiness.CreateInitializationCancellation(false, loader.Token);
        loader.Cancel();
        Check(!lifetime.IsCancellationRequested, "The loader timeout cannot cancel an already-returned boot task");
        Check(manual.IsCancellationRequested, "Manual initialization retains the loader's cancellation behavior");

        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        foreach (var coldStart in new[] { true, false })
        {
            try
            {
                using var unexpected = StartupReadiness.CreateInitializationCancellation(coldStart, cancelled.Token);
                throw new Exception("Already-cancelled load unexpectedly started");
            }
            catch (OperationCanceledException)
            {
                Check(true, "Both boot and manual initialization respect cancellation before entering startup");
            }
        }

        var elapsed = TimeSpan.Zero;
        var commands = new HashSet<string>(StringComparer.Ordinal);
        var budget = TimeSpan.FromSeconds(60);
        var poll = TimeSpan.FromSeconds(1);
        Check(await StartupReadiness.WaitAsync(() => StartupReadiness.IsDailyRoutinesReady(true, commands),
            budget, poll, lifetime.Token, () => elapsed, (delay, token) =>
            {
                elapsed += delay;
                if (elapsed >= TimeSpan.FromSeconds(59)) commands.Add("/pdr");
                return Task.CompletedTask;
            }) && elapsed == TimeSpan.FromSeconds(59), "Delayed exact registration releases at 59 seconds with an expired loader token");

        elapsed = TimeSpan.Zero;
        commands.Clear();
        Check(!await StartupReadiness.WaitAsync(() => StartupReadiness.IsDailyRoutinesReady(true, commands),
            budget, poll, lifetime.Token, () => elapsed, (delay, token) =>
            {
                elapsed += delay;
                return Task.CompletedTask;
            }) && elapsed == budget, "Loaded DR without /pdr continues independently at the 60-second deadline");

        elapsed = TimeSpan.Zero;
        Check(!await StartupReadiness.WaitAsync(() => elapsed >= budget, budget, TimeSpan.FromSeconds(70),
            lifetime.Token, () => elapsed, (delay, token) =>
            {
                elapsed += delay;
                return Task.CompletedTask;
            }) && elapsed == budget, "Registration at the deadline is reported as timeout and the final delay is capped");

        elapsed = TimeSpan.Zero;
        using var unloading = StartupReadiness.CreateInitializationCancellation(true, CancellationToken.None);
        try
        {
            await StartupReadiness.WaitAsync(() => false, budget, poll, unloading.Token, () => elapsed, (delay, token) =>
            {
                elapsed += delay;
                unloading.Cancel();
                return Task.CompletedTask;
            });
            throw new Exception("Unloaded startup continued");
        }
        catch (OperationCanceledException)
        {
            Check(elapsed < budget, "Plugin unload cancels its independent boot lifetime before readiness or timeout");
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }
}
