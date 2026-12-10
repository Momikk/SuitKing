using System.Numerics;
using FFXIVClientStructs.FFXIV.Component.GUI;
using KamiToolKit.Core.Primitives;
using KamiToolKit.UI;
using KamiToolKit.UI.Nodes;
using KamiToolKit.UI.Nodes.Components;
using Lumina.Data.Parsing.Uld;
using Lumina.Excel.Sheets;

namespace SuitKing.Windows;

internal sealed unsafe class QualityPreviewWindow(Plugin plugin) : NativeAddon
{
    private QualityNormalizationPlan? plan;
    internal QualityNormalizationPlan? Preview => IsOpen && !IsClosing ? plan : null;
    internal string? PreviewId { get; private set; }

    internal void ConfirmPreview()
    {
        var expected = Preview;
        if (expected is null || PreviewId is null) return;
        // Invalidate the token before closing. A native hide/finalize must not cancel this accepted plan.
        PreviewId = null;
        base.Close();
        plugin.Quality.Confirm(expected);
    }

    internal void CancelPreview()
    {
        PreviewId = null;
        plugin.Quality.Stop("已取消预览。");
        Close();
    }

    public new void Close()
    {
        InvalidatePreview();
        if (IsAllocated && !IsClosing) base.Close();
    }

    private void InvalidatePreview()
    {
        if (PreviewId is null) return;
        PreviewId = null;
        plugin.Quality.Stop("已取消预览。");
    }

    protected override void OnHide(AtkUnitBase* addon) => InvalidatePreview();

    private readonly List<TextNode> labels = [];
    private TextButtonNode? confirm;
    private TextButtonNode? cancel;

    internal void Present(QualityNormalizationPlan value)
    {
        if (IsAllocated) return;
        plan = value;
        PreviewId = Guid.NewGuid().ToString("N");
        // Header, seven-to-fourteen content rows, one compact button row and margins.
        Size = new(520, 92 + (value.PrismCount + 5) * 22);
        Open();
        if (!IsAllocated) InvalidatePreview();
    }

    protected override void OnSetup(AtkUnitBase* addon, Span<AtkValue> values)
    {
        if (WindowNode is WindowNode titleBar) titleBar.CloseButtonNode.OnClick = Close;
        if (plan == null) return;
        var origin = ContentStartPosition;
        float y = 0;
        void Line(string value, bool warning = false)
        {
            var node = new TextNode { String = value, Position = origin + new Vector2(0, y),
                Size = new(ContentSize.X, 22), FontSize = 13, AlignmentType = AlignmentType.Left,
                TextFlags = TextFlags.Ellipsis, TextTooltip = value };
            if (warning) node.TextColor = ColorHelper.GetColor(17);
            labels.Add(node); AddNode(node); y += 22;
        }
        Line(plan.Definition.Name);
        Line("HQ 降为 NQ 后无法恢复。仅处理下列本套装备。", true);
        foreach (var id in plan.Definition.Pieces.Where(id => plan.Stored.Pieces.Contains(id)))
            Line("取出并降为 NQ：" + Plugin.Data.GetExcelSheet<Item>().GetRow(id).Name.ExtractText());
        foreach (var item in plan.Additional) Line("一起存回：" + item.Name + "（NQ）");
        Line($"需要 {plan.Stored.Pieces.Count} 个物品栏空位、{plan.PrismCount} 个幻象棱晶。");
        Line("将暂时关闭投影台，降为 NQ 后自动打开存回。");
        Line("中途停止时，已取出的装备留在物品栏。", true);
        var buttonY = y + 12;
        var buttonX = (ContentSize.X - 346) / 2;
        confirm = new TextButtonNode { String = "确认转为 NQ 并存回", Position = origin + new Vector2(buttonX, buttonY),
            Size = new(230, 28), OnClick = ConfirmPreview };
        cancel = new TextButtonNode { String = "取消", Position = origin + new Vector2(buttonX + 246, buttonY),
            Size = new(100, 28), OnClick = CancelPreview };
        AddNode(confirm); AddNode(cancel);
    }

    protected override void OnFinalize(AtkUnitBase* addon)
    {
        InvalidatePreview();
        foreach (var node in labels) node.Dispose();
        labels.Clear(); confirm?.Dispose(); cancel?.Dispose(); confirm = cancel = null; plan = null;
    }
}
