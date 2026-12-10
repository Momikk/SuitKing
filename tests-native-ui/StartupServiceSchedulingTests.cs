using System.Reflection;
using System.Text.RegularExpressions;
using Dalamud.Plugin;
using KamiToolKit;

internal static class StartupServiceSchedulingTests
{
    internal static async Task RunAsync()
    {
        var plugin = DispatchProxy.Create<IDalamudPluginInterface, ToolkitServicesProxy>();
        var proxy = (ToolkitServicesProxy)(object)plugin;
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        try
        {
            await KamiToolKitLibrary.InitializeAsync(plugin, cancellationToken: cancelled.Token);
            throw new Exception("Cancelled Toolkit initialization unexpectedly continued");
        }
        catch (OperationCanceledException)
        {
            Check(proxy.ServiceLookups == 0, "Pre-cancelled Toolkit startup does not resolve or register native services");
        }

        try
        {
            await Task.Run(() => KamiToolKitLibrary.InitializeAsync(plugin)).WaitAsync(TimeSpan.FromSeconds(3));
            throw new Exception("Missing native service unexpectedly succeeded");
        }
        catch (InvalidOperationException error) when (error.Message == ToolkitServicesProxy.ServiceUnavailable)
        {
            Check(proxy.ServiceLookups == 1 && proxy.OtherCalls == 0,
                "Toolkit obtains native services through public GetService without synchronous object creation");
        }

        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../.."));
        var source = File.ReadAllText(Path.Combine(root, "SuitKing", "Plugin.cs"));
        Check(DispatchContaining(source, "KamiToolKitLibrary.InitializeAsync(") == "Task",
            "Plugin explicitly starts Toolkit initialization in Task.Run, outside Framework.Run");
        Check(DispatchContaining(source, "mainWindow = new NativeMainWindow") == "Framework",
            "Native window construction remains inside Framework.Run");
        Check(AppearsInOrder(source, "if (coldStart)", "StartupReadiness.WaitAsync(", "DailyRoutines",
            "CommandManager.Commands.Keys", "TimeSpan.FromSeconds(60)", "KamiToolKitLibrary.InitializeAsync("),
            "Only the cold-start path waits for both DR and command registration within the 60-second budget");
        const string regression = "await Framework.Run(() => { return KamiToolKitLibrary.InitializeAsync(pi); });";
        Check(DispatchContaining(regression, "KamiToolKitLibrary.InitializeAsync(") != "Task",
            "Thread-boundary check rejects wrapping the Toolkit entry point in Framework.Run");

        var shutdown = source[source.IndexOf("public async ValueTask DisposeAsync()", StringComparison.Ordinal)..];
        Check(AppearsInOrder(shutdown, "initializationCancellation?.Cancel();", "await initializationTask;",
            "mainWindow?.Close();", "QualityPreview?.Close();", "DeliveryPreview?.Close();",
            "await mainWindow.DisposeAsync()", "await QualityPreview.DisposeAsync()",
            "await DeliveryPreview.DisposeAsync()", "await KamiToolKitLibrary.DisposeAsync()")
            && DispatchContaining(shutdown, "mainWindow?.Close();") == "Framework",
            "Plugin unload cancels startup, requests native closes on Framework, and awaits all three releases before Toolkit disposal");

        var toolkit = File.ReadAllText(Path.Combine(root, "vendor", "KamiToolKit", "KamiToolKitLibrary.cs"));
        Check(AppearsInOrder(toolkit, "await LoadAddonConfigFileAsync()", "IFramework.Get().Run(",
            "cancellationToken.ThrowIfCancellationRequested();", "NativeAddon.InitializeCloseCallback();"),
            "Toolkit dispatches the native callback after config I/O and rechecks cancellation on the framework thread");
        var addonRoot = Path.Combine(root, "vendor", "KamiToolKit", "Core", "Primitives", "NativeAddon");
        var callbacks = File.ReadAllText(Path.Combine(addonRoot, "NativeAddon.VirtualTable.cs"));
        Check(AppearsInOrder(callbacks, "private void Finalizer(", "isFinalized = true", "OnFinalize(addon)")
            && AppearsInOrder(callbacks, "private AtkEventListener* Destructor(", "originalVirtualTable->Dtor(addon, flags)", "WindowNode = null;"),
            "Native Finalize guards stale titles before managed cleanup and Dtor discards the old WindowNode");
        var closing = File.ReadAllText(Path.Combine(addonRoot, "NativeAddon.Functions.cs"));
        var closeAsync = closing[closing.IndexOf("public Task CloseAsync(", StringComparison.Ordinal)..];
        Check(AppearsInOrder(closeAsync, "CloseAndWaitForReleaseAsync(", "framework.Run(Close)",
            "framework.Run(", "framework.DelayTicks(1)"),
            "Production CloseAsync wires framework-dispatched close, release observation, and frame yielding");
    }

    private static bool AppearsInOrder(string source, params string[] fragments)
    {
        var start = 0;
        foreach (var fragment in fragments)
        {
            var match = source.IndexOf(fragment, start, StringComparison.Ordinal);
            if (match < 0) return false;
            start = match + fragment.Length;
        }
        return true;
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
}

public class ToolkitServicesProxy : DispatchProxy
{
    internal const string ServiceUnavailable = "test native service unavailable";
    internal int ServiceLookups;
    internal int OtherCalls;

    protected override object? Invoke(MethodInfo? method, object?[]? arguments)
    {
        if (method?.Name == "GetService")
        {
            ServiceLookups++;
            throw new InvalidOperationException(ServiceUnavailable);
        }
        OtherCalls++;
        throw new InvalidOperationException("Unexpected service call in Toolkit startup test: " + method?.Name);
    }
}
