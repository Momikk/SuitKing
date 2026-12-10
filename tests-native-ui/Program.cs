using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using KamiToolKit.Core.Primitives;
using KamiToolKit.UI.Nodes.Components;
using FFXIVClientStructs.FFXIV.Component.GUI;

AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "XIVLauncherCN", "addon", "Hooks", "dev", name.Name + ".dll");
    return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
};
RunTitles();
WindowBehaviorTests.Run();
await NativeReleaseTests.RunAsync();
await StartupServiceSchedulingTests.RunAsync();

[MethodImpl(MethodImplOptions.NoInlining)]
static unsafe void RunTitles()
{
    const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
    var addon = (NativeAddon)RuntimeHelpers.GetUninitializedObject(typeof(NativeAddon));
    GC.SuppressFinalize(addon);
    var setWindow = typeof(NativeAddon).GetProperty("WindowNode", flags)!;
    var setAllocation = typeof(NativeAddon).GetProperty("InternalAddon", flags)!;

    // No native nodes are created. The virtual override counts accidental access to a released node.
    TrackingWindow NewWindow()
    {
        var window = (TrackingWindow)RuntimeHelpers.GetUninitializedObject(typeof(TrackingWindow));
        GC.SuppressFinalize(window);
        return window;
    }

    var oldWindow = NewWindow();
    setWindow.SetValue(addon, oldWindow);
    addon.Title = "处理品质冲突";
    addon.Subtitle = "重复打开";
    Check(oldWindow.Calls == 0 && addon.Title.ToString() == "处理品质冲突"
        && addon.Subtitle?.ToString() == "重复打开", "Closed addon caches both titles without touching stale nodes");

    AtkUnitBase native = default;
    setAllocation.SetValue(addon, Pointer.Box(&native, typeof(AtkUnitBase*)));
    addon.Title = "新标题";
    addon.Subtitle = "新副标题";
    Check(oldWindow.Calls == 2, "Active addon updates both titles immediately");

    var closing = typeof(NativeAddon).GetProperty("IsClosing")!;
    closing.SetValue(addon, true);
    addon.Title = "关闭过渡";
    addon.Subtitle = "仍分配";
    Check(oldWindow.Calls == 2 && addon.Title.ToString() == "关闭过渡"
        && addon.Subtitle?.ToString() == "仍分配", "The close animation caches titles while the old allocation still exists");

    // Isolate the finalizer guard from the explicit Close/Hide guard.
    closing.SetValue(addon, false);
    var finalizing = typeof(NativeAddon).GetField("isFinalized", flags)!;
    finalizing.SetValue(addon, true);
    addon.Title = "下次打开";
    addon.Subtitle = "已关闭";
    Check(oldWindow.Calls == 2, "Finalized addon ignores stale nodes before native destructor completes");
    Check(addon.Title.ToString() == "下次打开" && addon.Subtitle?.ToString() == "已关闭",
        "Closing addon caches titles for the next allocation");

    // Simulate the post-destructor managed state and the next allocation, without calling native Free.
    setAllocation.SetValue(addon, Pointer.Box((AtkUnitBase*)null, typeof(AtkUnitBase*)));
    setWindow.SetValue(addon, null);
    addon.Title = "再次打开";
    addon.Subtitle = "新的预览";
    Check(oldWindow.Calls == 2, "After destruction, title changes cannot write into the released node");
    var reopened = NewWindow();
    setWindow.SetValue(addon, reopened);
    setAllocation.SetValue(addon, Pointer.Box(&native, typeof(AtkUnitBase*)));
    finalizing.SetValue(addon, false);
    addon.Title = "再次打开";
    addon.Subtitle = "新的预览";
    Check(reopened.Calls == 2 && reopened.LastTitle == "再次打开" && reopened.LastSubtitle == "新的预览"
        && oldWindow.Calls == 2, "Reopened addon sends titles to its own node only");
}

static void Check(bool value, string message)
{
    if (!value) throw new Exception(message);
    Console.WriteLine("PASS: " + message);
}

sealed class TrackingWindow : WindowNode
{
    internal int Calls;
    internal string? LastTitle;
    internal string? LastSubtitle;

    public override void SetTitle(string title, string? subtitle = null)
    {
        Calls++;
        LastTitle = title;
        LastSubtitle = subtitle;
    }
}
