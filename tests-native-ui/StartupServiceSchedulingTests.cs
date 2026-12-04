using System.Reflection;
using System.Text.RegularExpressions;
using Dalamud.Plugin;
using KamiToolKit;

internal static class StartupServiceSchedulingTests
{
    internal static async Task RunAsync()
    {
        var failingPlugin = DispatchProxy.Create<IDalamudPluginInterface, PendingServicesProxy>();
        var failingProxy = (PendingServicesProxy)(object)failingPlugin;
        var failingInitialization = KamiToolKitLibrary.InitializeAsync(failingPlugin);
        failingProxy.FailServices();
        try
        {
            await failingInitialization.WaitAsync(TimeSpan.FromSeconds(2));
            throw new Exception("Failed service injection unexpectedly succeeded");
        }
        catch (InvalidOperationException error) when (error.Message == "injected service failure")
        {
            Check(failingProxy.ServiceLookups == 0, "Failed async injection does not access native services");
        }
        await KamiToolKitLibrary.DisposeAsync();
        Check(failingProxy.ServiceLookups == 0, "Disposal after failed injection skips unavailable native services");

        var plugin = DispatchProxy.Create<IDalamudPluginInterface, PendingServicesProxy>();
        var proxy = (PendingServicesProxy)(object)plugin;
        using var cancellation = new CancellationTokenSource();
        var context = new RecordingContext();
        var previous = SynchronizationContext.Current;
        Task initialization;
        SynchronizationContext.SetSynchronizationContext(context);
        try
        {
            // Exercise the shipped Toolkit entry point with DI deliberately held pending.
            initialization = KamiToolKitLibrary.InitializeAsync(plugin, cancellationToken: cancellation.Token);
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }
        Check(proxy.AsyncCreateCalls == 1 && !initialization.IsCompleted,
            "Toolkit returns an incomplete task while public async services are pending");
        cancellation.Cancel();
        Check(!initialization.IsCompleted,
            "Unload retains ownership of the in-flight injection until its task finishes");
        await Task.Run(proxy.CompleteServices);
        try
        {
            await initialization.WaitAsync(TimeSpan.FromSeconds(2));
            throw new Exception("Cancelled Toolkit initialization unexpectedly continued");
        }
        catch (OperationCanceledException)
        {
            Check(proxy.ServiceLookups == 0,
                "Cancellation after service injection stops before native services or callbacks are accessed");
        }
        Check(context.Posts == 0,
            "Async service resolution does not capture the caller's synchronization context");

        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../.."));
        var source = File.ReadAllText(Path.Combine(root, "SuitKing", "Plugin.cs"));
        Check(DispatchContaining(source, "KamiToolKitLibrary.InitializeAsync(") == "Task",
            "Plugin explicitly starts Toolkit initialization in Task.Run, outside Framework.Run");
        Check(DispatchContaining(source, "mainWindow = new NativeMainWindow") == "Framework",
            "Native window construction remains inside Framework.Run");
        const string regression = "await Framework.Run(() => { return KamiToolKitLibrary.InitializeAsync(pi); });";
        Check(DispatchContaining(regression, "KamiToolKitLibrary.InitializeAsync(") != "Task",
            "Thread-boundary regression check rejects wrapping the Toolkit entry point in Framework.Run");
    }

    private static string? DispatchContaining(string source, string target)
    {
        var position = source.IndexOf(target, StringComparison.Ordinal);
        string? dispatcher = null;
        foreach (Match match in Regex.Matches(source, @"\b(Task|Framework)\.Run\s*\(\s*\(\)\s*=>\s*\{"))
        {
            var depth = 1;
            var end = match.Index + match.Length;
            for (; end < source.Length && depth != 0; end++)
            {
                if (source[end] == '{') depth++;
                else if (source[end] == '}') depth--;
            }
            if (match.Index < position && position < end) dispatcher = match.Groups[1].Value;
        }
        return dispatcher;
    }

    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    private sealed class RecordingContext : SynchronizationContext
    {
        internal int Posts;
        public override void Post(SendOrPostCallback callback, object? state)
        {
            Interlocked.Increment(ref Posts);
            ThreadPool.QueueUserWorkItem(_ => callback(state));
        }
    }
}

public class PendingServicesProxy : DispatchProxy
{
    internal int AsyncCreateCalls;
    internal int ServiceLookups;
    private object? completion;
    private Type? serviceType;

    protected override object? Invoke(MethodInfo? method, object?[]? arguments)
    {
        if (method!.Name == "CreateAsync")
        {
            AsyncCreateCalls++;
            serviceType = method.GetGenericArguments()[0];
            var type = typeof(TaskCompletionSource<>).MakeGenericType(serviceType);
            completion = Activator.CreateInstance(type, TaskCreationOptions.RunContinuationsAsynchronously)!;
            return type.GetProperty("Task")!.GetValue(completion);
        }
        if (method.Name == "GetService") ServiceLookups++;
        throw new InvalidOperationException("Unexpected synchronous/native access in startup test: " + method.Name);
    }

    internal void FailServices()
    {
        completion!.GetType().GetMethod("SetException", [typeof(Exception)])!
            .Invoke(completion, [new InvalidOperationException("injected service failure")]);
    }

    internal void CompleteServices()
    {
        var service = Activator.CreateInstance(serviceType!, nonPublic: true);
        completion!.GetType().GetMethod("SetResult")!.Invoke(completion, [service]);
    }
}
