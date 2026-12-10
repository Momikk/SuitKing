using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using FFXIVClientStructs.FFXIV.Component.GUI;
using KamiToolKit.Core.Primitives;

internal static class WindowBehaviorTests
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    internal static unsafe void Run()
    {
        var assembly = Assembly.Load("SuitKing");
        var pluginType = assembly.GetType("SuitKing.Plugin", throwOnError: true)!;
        var plugin = RuntimeHelpers.GetUninitializedObject(pluginType);
        var quality = Create("SuitKing.QualityNormalizer");
        Set(plugin, "Quality", quality);
        var qualityPreview = Create("SuitKing.Windows.QualityPreviewWindow");
        Set(plugin, "QualityPreview", qualityPreview);
        Set(qualityPreview, "PreviewId", "pending quality");
        Call(qualityPreview, "OnHide", NullAddon());
        Check(Get(qualityPreview, "PreviewId") is null && Equals(Get(quality, "Status"), "已取消预览。"),
            "Native hide invalidates a pending quality preview and cancels its plan");

        const string accepted = "accepted restore waits for release";
        Set(quality, "Status", accepted);
        Call(qualityPreview, "OnFinalize", NullAddon());
        Check(Equals(Get(quality, "Status"), accepted),
            "Finalizing an already-consumed quality token does not cancel the accepted job");
        Set(qualityPreview, "PreviewId", "finalize without hide");
        Call(qualityPreview, "OnFinalize", NullAddon());
        Check(Get(qualityPreview, "PreviewId") is null && Equals(Get(quality, "Status"), "已取消预览。"),
            "Direct native Finalize also invalidates a pending quality preview");

        var delivery = Create("SuitKing.ExpertDeliveryPreviewController");
        Set(plugin, "Delivery", delivery);
        var deliveryPreview = Create("SuitKing.Windows.ExpertDeliveryPreviewWindow");
        var submission = Get(delivery, "Submission")!;
        Set(deliveryPreview, "PreviewId", "pending delivery");
        SetField(delivery, "pendingLevel", 660);
        Call(deliveryPreview, "OnHide", NullAddon());
        Check(Get(deliveryPreview, "PreviewId") is null && Equals(Get(delivery, "PreviewPending"), false),
            "Native hide invalidates the expert-delivery token and pending preview read");

        var suspendedPreview = Create("SuitKing.Windows.ExpertDeliveryPreviewWindow");
        var phase = submission.GetType().GetField("phase", Instance)!;
        phase.SetValue(submission, Enum.Parse(phase.FieldType, "Select"));
        SetField(suspendedPreview, "submissionClose", true);
        SetField(suspendedPreview, "restoreAfterSubmission", true);
        Call(suspendedPreview, "OnHide", NullAddon());
        Call(suspendedPreview, "OnFinalize", NullAddon());
        Check(Equals(Get(submission, "IsRunning"), true),
            "Native hide and Finalize during submission suspend leave the active job running");

        var main = Create("SuitKing.Windows.NativeMainWindow");
        AtkUnitBase allocation = default;
        SetNative(main, "InternalAddon", Pointer.Box(&allocation, typeof(AtkUnitBase*)));
        SetNative(main, "IsClosing", true);
        SetField(main, "pendingOpen", true);
        Call(main, "TickPendingOpen");
        Check(Equals(main.GetType().GetField("pendingOpen", Instance)!.GetValue(main), true),
            "Rapid reopen stays queued while the old native window allocation closes");
        Set(qualityPreview, "PreviewId", "parent closes this preview");
        Call(main, "Close");
        Check(Get(qualityPreview, "PreviewId") is null,
            "Explicit parent close invalidates its quality preview before native teardown");
        Check(Equals(main.GetType().GetField("pendingOpen", Instance)!.GetValue(main), false),
            "An explicit close cancels a queued main-window reopen");

        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../..", "SuitKing", "Windows"));
        foreach (var window in new[]
                 { "NativeMainWindow.cs", "QualityPreviewWindow.cs", "ExpertDeliveryPreviewWindow.cs" })
        {
            var source = File.ReadAllText(Path.Combine(root, window));
            Check(source.Contains("CloseButtonNode.OnClick = Close", StringComparison.Ordinal),
                window + " routes the title-bar X through its explicit cancellation-aware Close");
        }
        foreach (var window in new[] { "NativeMainWindow.cs", "ExpertDeliveryPreviewWindow.cs" })
        {
            var source = File.ReadAllText(Path.Combine(root, window));
            var list = Regex.Match(source, @"new\s+ListNode<[^>]+>\s*\{[^}]*\}").Value;
            Check(list.Contains("EnableSelection = false", StringComparison.Ordinal)
                && list.Contains("SelectOnNavigation = false", StringComparison.Ordinal),
                window + " prevents list-level defaults from turning equipment rows into selection targets");
        }

        object Create(string name)
        {
            var type = assembly.GetType(name, throwOnError: true)!;
            var value = type.GetConstructor(Instance, binder: null, [pluginType], modifiers: null)!.Invoke([plugin]);
            // Synthetic wrappers intentionally have no game-owned allocation or toolkit registration.
            GC.SuppressFinalize(value);
            return value;
        }
    }

    private static unsafe object NullAddon() => Pointer.Box((AtkUnitBase*)null, typeof(AtkUnitBase*));
    private static object? Get(object value, string name) => value.GetType().GetProperty(name, Instance)!.GetValue(value);
    private static void Set(object value, string name, object? argument)
    {
        var property = value.GetType().GetProperty(name, Instance)!;
        if (property.SetMethod is not null)
            property.SetValue(value, argument);
        else
            SetField(value, $"<{name}>k__BackingField", argument);
    }
    private static void SetField(object value, string name, object? argument)
        => value.GetType().GetField(name, Instance)!.SetValue(value, argument);
    private static void SetNative(object value, string name, object? argument)
        => typeof(NativeAddon).GetProperty(name, Instance)!.SetValue(value, argument);
    private static void Call(object value, string name, params object?[] arguments)
        => value.GetType().GetMethod(name, Instance)!.Invoke(value, arguments);

    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }
}
