using System.Numerics;
using FFXIVClientStructs.FFXIV.Component.GUI;
using KamiToolKit.Core.Primitives;
using KamiToolKit.Core.Interfaces;
using KamiToolKit.UI.Nodes;
using KamiToolKit.UI.Nodes.Components;
using KamiToolKit.UI.Nodes.Layout;
using Lumina.Data.Parsing.Uld;

namespace SuitKing.Windows;

internal sealed unsafe class ExpertDeliveryPreviewWindow(Plugin plugin) : NativeAddon
{
    private NumericInputNode? level;
    private TextButtonNode? preview;
    private TextButtonNode? submit;
    private ExpertDeliveryPreviewPlan? approved;
    private ulong previewCharacter;
    internal string? PreviewId { get; private set; }
    internal ExpertDeliveryPreviewPlan? Preview => IsOpen && !IsClosing && previewCharacter == Plugin.Player.ContentId ? approved : null;
    internal bool CanShowPlan => IsOpen && !IsClosing && summary != null;
    internal string PreviewStatus { get; private set; } = "";
    internal int PreviewStopLevel { get; private set; }

    internal void SetStopLevel(int value)
    {
        lastLevel = value;
        if (!IsClosing && level != null && level.Value != value) level.SetValueSilent(value);
    }

    internal void ConfirmPreview()
    {
        var plan = Preview;
        if (PreviewId is null || plan is null) return;
        PreviewId = null;
        plugin.Delivery.Submission.Start(PreviewStopLevel, plan);
    }

    public new void Close()
    {
        pendingOpen = false;
        if (IsAllocated) OnPreviewClosing();
        else CancelPreviewRequest();
        if (IsAllocated && !IsClosing) base.Close();
    }

    private void CancelPreviewRequest()
    {
        PreviewId = null;
        approved = null;
        plugin.Delivery.CancelPending();
    }

    private void OnPreviewClosing()
    {
        if (closingHandled) return;
        closingHandled = true;
        CancelPreviewRequest();
        if (!submissionClose) plugin.Delivery.Submission.Stop("预览窗口已关闭。");
    }

    protected override void OnHide(AtkUnitBase* addon) => OnPreviewClosing();

    private TextNode? summary;
    private TextNode? stop;
    private ListNode<ExpertDeliveryCandidate, ExpertDeliveryPreviewRow>? list;
    private readonly List<TextNode> labels = [];
    private int lastLevel = 660;
    private bool pendingOpen;
    private bool closingHandled;
    private bool submissionClose;
    private bool restoreAfterSubmission;
    private string? completionStatus;
    internal void Present()
    {
        if (plugin.Delivery.Submission.IsRunning || (IsOpen && !IsClosing)) return;
        // Finish the previous allocation's cancellation before a new IPC request can queue its preview.
        if (IsClosing) OnPreviewClosing();
        pendingOpen = true;
        TickPendingOpen();
    }

    internal void TickPendingOpen()
    {
        if (!pendingOpen || IsAllocated || plugin.Delivery.Submission.IsRunning) return;
        pendingOpen = false;
        Open();
    }
    // The live CN client defers its reward page while this custom addon remains allocated.
    // Release it before selecting equipment; retain Stop on the native supply window.
    internal void SuspendForSubmission()
    {
        submissionClose = true;
        restoreAfterSubmission = true;
        completionStatus = null;
        Close();
    }
    internal void RestoreAfterSubmission()
    {
        if (!restoreAfterSubmission || IsAllocated || plugin.Delivery.Submission.IsRunning) return;
        restoreAfterSubmission=false;
        Present();
    }
    internal void CancelRestore() { restoreAfterSubmission=false; completionStatus=null; }
    protected override void OnSetup(AtkUnitBase* addon, Span<AtkValue> values)
    {
        if (WindowNode is WindowNode titleBar) titleBar.CloseButtonNode.OnClick = Close;
        closingHandled = false;
        var origin = ContentStartPosition;
        void Label(string value, float y)
        {
            var node = new TextNode { String = value, Position = origin + new Vector2(0,y), Size = new(ContentSize.X,22),
                FontSize = 13, AlignmentType = AlignmentType.Left };
            labels.Add(node); AddNode(node);
        }
        Label("先生成预览，再点击提交 · 固定排除穿戴及职业配装物品",0);
        Label("停止品级（仅提交低于此值的装备）",30);
        level = new NumericInputNode { Position = origin + new Vector2(270,26), Size = new(96,28), Min = 1, Max = 9999, Value = lastLevel };
        level.OnValueUpdate = value => { lastLevel = value; plugin.Delivery.CancelPending(); SetStatus("品级已改变，请重新生成预览。"); };
        AddNode(level);
        preview = new TextButtonNode { String = "生成预览", Position = origin + new Vector2(378,26), Size = new(112,28),
            OnClick = () => { if (!IsClosing) plugin.Delivery.Request(level.Value); } };
        AddNode(preview);
        submit = new TextButtonNode { String = "提交", Position = origin + new Vector2(502,26), Size = new(100,28),
            IsEnabled = false, TextTooltip = "将预览中的装备逐件换取军票；装备会被消耗，再次点击停止。",
            OnClick = () => { if (plugin.Delivery.Submission.IsRunning) plugin.Delivery.Submission.Stop("已停止；已确认的提交仍可能完成。");
                else ConfirmPreview(); } };
        AddNode(submit);
        summary = new TextNode { Position = origin + new Vector2(0,62), Size = new(ContentSize.X,24), FontSize = 13, AlignmentType = AlignmentType.Left };
        AddNode(summary);
        var rowWidth = ContentSize.X - 16;
        foreach (var column in new[] { ("装备名称",0f,rowWidth-300), ("品级",rowWidth-290,60f),
            ("军票",rowWidth-220,80f), ("所在位置",rowWidth-130,130f) })
        {
            var node = new TextNode { String = column.Item1, Position = origin + new Vector2(column.Item2,90),
                Size = new(column.Item3,22), FontSize = 13, AlignmentType = AlignmentType.Left };
            labels.Add(node); AddNode(node);
        }
        list = new ListNode<ExpertDeliveryCandidate, ExpertDeliveryPreviewRow> { Position = origin + new Vector2(0,116),
            Size = new(ContentSize.X,ContentSize.Y-186), EnableSelection = false, SelectOnNavigation = false, ItemSpacing = 0 };
        list.NoResultsTextNode.TextId = 0; list.NoResultsTextNode.String = "输入停止品级，点击生成预览。";
        AddNode(list);
        stop = new TextNode { Position = origin + new Vector2(0,ContentSize.Y-60), Size = new(ContentSize.X,24),
            FontSize = 12, AlignmentType = AlignmentType.Left, TextFlags = TextFlags.Ellipsis };
        AddNode(stop);
        Label("按品级升序排列；这是当前快照，装备变动后请重新生成。",ContentSize.Y-30);
        SetStatus(completionStatus ?? "输入停止品级，点击生成预览。");
        completionStatus=null;
    }
    internal void SetStatus(string value)
    {
        PreviewStatus = value;
        PreviewId = null;
        approved = null;
        if (!IsAllocated || IsClosing || summary == null) return;
        summary.String = value;
        if (submit != null) submit.IsEnabled = false;
        if (list != null) { list.Options = []; list.NoResultsTextNode.String = value; }
        if (stop != null) stop.String = "";
    }
    internal void ShowPlan(ExpertDeliveryPreviewPlan value, int stopLevel)
    {
        if (!CanShowPlan || list == null || summary == null || stop == null) return;
        approved = value;
        PreviewStopLevel = stopLevel;
        previewCharacter = Plugin.Player.ContentId;
        PreviewId = Guid.NewGuid().ToString("N");
        PreviewStatus = "";
        list.Options = value.Items.ToList();
        list.NoResultsTextNode.String = "没有拟提交的装备。";
        summary.String = $"拟提交 {value.Items.Count} 件 · 预计获得 {value.Items.Sum(item => (long)item.SealReward):N0} 军票 · 预计余额 {value.SealsAfter:N0}";
        stop.String = value.StopReason; stop.TextTooltip = value.StopReason;
    }
    protected override void OnUpdate(AtkUnitBase* addon)
    {
        if (IsClosing) return;
        var running = plugin.Delivery.Submission.IsRunning;
        if (level != null) level.IsEnabled = !running;
        if (preview != null) preview.IsEnabled = !running;
        if (submit != null) { submit.String = running ? "停止提交" : "提交"; submit.IsEnabled = running || approved?.Items.Count > 0; }
        if (running && summary != null) summary.String = plugin.Delivery.Submission.Status;
    }
    internal void FinishSubmission(string status)
    {
        PreviewStatus = status;
        if (restoreAfterSubmission) completionStatus=status;
        else SetStatus(status);
    }
    protected override void OnFinalize(AtkUnitBase* addon)
    {
        OnPreviewClosing();
        submissionClose = false;
        foreach (var node in labels) node.Dispose(); labels.Clear();
        level?.Dispose(); preview?.Dispose(); submit?.Dispose(); submit = null; summary?.Dispose(); stop?.Dispose(); list?.Dispose();
        level = null; preview = null; summary = stop = null; list = null;
    }
}

internal sealed class ExpertDeliveryPreviewRow : ListItemNode<ExpertDeliveryCandidate>, IListItemNode
{
    public static float ItemHeight => 28;
    private readonly TextNode name;
    private readonly TextNode level;
    private readonly TextNode reward;
    private readonly TextNode location;
    public ExpertDeliveryPreviewRow()
    {
        EnableSelection = false;
        TextNode Cell() => new() { FontSize = 13, AlignmentType = AlignmentType.Left, TextFlags = TextFlags.Ellipsis };
        name = Cell(); level = Cell(); reward = Cell(); location = Cell();
        name.AttachNode(this); level.AttachNode(this); reward.AttachNode(this); location.AttachNode(this);
    }
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        if (name == null) return;
        name.Position = new(0,0); name.Size = new(Width-300,28);
        level.Position = new(Width-290,0); level.Size = new(60,28);
        reward.Position = new(Width-220,0); reward.Size = new(80,28);
        location.Position = new(Width-130,0); location.Size = new(130,28);
    }
    protected override void SetNodeData(ExpertDeliveryCandidate data)
    {
        ShowClickableCursor = false;
        name.String = data.Name + (data.Key.HighQuality ? "（HQ）" : ""); level.String = data.ItemLevel.ToString();
        reward.String = data.SealReward.ToString(); location.String = data.Location;
        TextTooltip = $"{data.Name} · 品级 {data.ItemLevel} · {data.SealReward} 军票 · {data.Location}";
    }
}
