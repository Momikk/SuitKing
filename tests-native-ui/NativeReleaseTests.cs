using System.Reflection;
using KamiToolKit.Core.Primitives;

internal static class NativeReleaseTests
{
    internal static async Task RunAsync()
    {
        var closeAndWait = typeof(NativeAddon).GetMethod("CloseAndWaitForReleaseAsync",
            BindingFlags.Static | BindingFlags.NonPublic)!
            .CreateDelegate<Func<Func<Task>, Func<Task<bool>>, Func<Task>, Task>>();

        var timeline = new List<string>();
        var oneMoreFrame = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var firstFrame = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var frames = new Queue<Task>([firstFrame.Task, oneMoreFrame.Task]);
        var awaitingSecondFrame = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var allocations = new Queue<bool>([true, true, false]);
        // Like Framework.Run from the framework thread, both callbacks may complete synchronously.
        var release = closeAndWait(
            () => { timeline.Add("close"); return Task.CompletedTask; },
            () => { timeline.Add("check"); return Task.FromResult(allocations.Dequeue()); },
            () =>
            {
                timeline.Add("frame");
                var frame = frames.Dequeue();
                if (frames.Count == 0) awaitingSecondFrame.TrySetResult();
                return frame;
            });
        Check(!release.IsCompleted && timeline.SequenceEqual(["close", "check", "frame"]),
            "An inline close request yields to the next frame while native allocation remains");

        firstFrame.SetResult();
        await awaitingSecondFrame.Task.WaitAsync(TimeSpan.FromSeconds(3));
        Check(!release.IsCompleted, "An addon still allocated one frame after closing must keep unload pending");
        oneMoreFrame.SetResult();
        await release.WaitAsync(TimeSpan.FromSeconds(3));
        Check(timeline.SequenceEqual(["close", "check", "frame", "check", "frame", "check"]),
            "Unload observes native release before allowing Toolkit cleanup and sends Close just once");

        var idleFrameRequested = false;
        await closeAndWait(() => Task.CompletedTask, () => Task.FromResult(false), () =>
        {
            idleFrameRequested = true;
            return Task.CompletedTask;
        });
        Check(!idleFrameRequested, "An already released addon does not delay unload by a frame");
    }

    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }
}
