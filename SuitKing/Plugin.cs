using Dalamud.Game.Command;
using KamiToolKit;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using SuitKing.Windows;

namespace SuitKing;

public sealed class Plugin : IAsyncDalamudPlugin
{
    public const string DresserAddonName = "MiragePrismPrismBox";
    private const string SelectionAddonName = "MiragePrismPrismBoxCrystallize";
    private const string CommandName = "/suitking";

    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;
    [PluginService] internal static IGameGui GameGui { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;
    [PluginService] internal static ITextureProvider Textures { get; private set; } = null!;
    [PluginService] internal static IAddonLifecycle Addons { get; private set; } = null!;
    [PluginService] internal static IDataManager Data { get; private set; } = null!;
    [PluginService] internal static IToastGui Toasts { get; private set; } = null!;
    [PluginService] internal static IPlayerState Player { get; private set; } = null!;
    [PluginService] internal static ICondition Conditions { get; private set; } = null!;
    [PluginService] internal static IObjectTable Objects { get; private set; } = null!;
    [PluginService] internal static ITargetManager Targets { get; private set; } = null!;
    [PluginService] internal static IClientState ClientState { get; private set; } = null!;

    private NativeMainWindow mainWindow = null!;
    private NativeEquipmentHighlighter? highlighter;
    private readonly object initializationLock = new();
    private CancellationTokenSource? initializationCancellation;
    private Task? initializationTask;
    private bool toolkitStarted;
    private long nextScan;
    private ulong characterId;
    private bool selectionWasOpen;
    private string? lastError;
    private bool isDisposing;
    private SuitKingIpc? ipc;

    internal NativeMainWindow MainWindow => mainWindow;
    internal bool IsDisposing => isDisposing;
    internal bool HasRunningJob => Completion.IsRunning || CabinetStore.IsRunning || Creation.IsRunning
        || Quality.IsRunning || Delivery.Submission.IsRunning;

    internal OutfitInventoryReader Inventory { get; } = new();
    internal Configuration Config { get; }
    internal OutfitAutoCompleter Completion { get; }
    internal CabinetAutoStore CabinetStore { get; }
    internal QualityNormalizer Quality { get; }
    internal OutfitCreator Creation { get; }
    internal ExpertDeliveryPreviewController Delivery { get; private set; } = null!;
    internal ExpertDeliveryPreviewWindow DeliveryPreview { get; private set; } = null!;
    internal QualityPreviewWindow QualityPreview { get; private set; } = null!;
    public bool IsCabinetOpen { get; private set; }
    public bool IsCabinetStoreOpen => IsCabinetOpen && IsVisible("Cabinet");
    public bool IsDresserOpen { get; private set; }

    public Plugin()
    {
        Config = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        Completion = new OutfitAutoCompleter(this);
        CabinetStore = new CabinetAutoStore(this);
        Quality = new QualityNormalizer(this);
        Creation = new OutfitCreator(this);
    }

    public Task LoadAsync(CancellationToken cancellationToken)
    {
        lock (initializationLock)
        {
            if (isDisposing) return Task.CompletedTask;
            if (initializationTask is not null)
                return PluginInterface.Reason == PluginLoadReason.Boot ? Task.CompletedTask : initializationTask;

            var coldStart = PluginInterface.Reason == PluginLoadReason.Boot;
            initializationCancellation = StartupReadiness.CreateInitializationCancellation(coldStart, cancellationToken);
            var token = initializationCancellation.Token;
            // Return basic boot loading before observing other plugins. The loader can now finish loading DR.
            initializationTask = Task.Run(() => InitializeNativeAsync(coldStart, token), CancellationToken.None);
            return coldStart ? Task.CompletedTask : initializationTask;
        }
    }

    private async Task InitializeNativeAsync(bool coldStart, CancellationToken cancellationToken)
    {
        try
        {
            if (coldStart)
            {
                Log.Information("SuitKing basic load complete; waiting up to 60 seconds for DailyRoutines and exact /pdr registration.");
                var released = await StartupReadiness.WaitAsync(
                    () => StartupReadiness.IsDailyRoutinesReady(
                        PluginInterface.InstalledPlugins.Any(plugin => plugin.InternalName == "DailyRoutines" && plugin.IsLoaded),
                        CommandManager.Commands.Keys),
                    TimeSpan.FromSeconds(60), TimeSpan.FromMilliseconds(100), cancellationToken);
                Log.Information("SuitKing native initialization released: {Reason}.",
                    released ? "DailyRoutines loaded and exact /pdr registered" : "60-second readiness wait reached; continuing independently");
            }
            else
            {
                Log.Information("SuitKing native initialization released: manual load ({Reason}).", PluginInterface.Reason);
            }

            // Service resolution can require the game thread. Start the toolkit on a worker,
            // then marshal only native callbacks and window operations through Framework.Run.
            await Task.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                toolkitStarted = true;
                Log.Information("SuitKing toolkit initialization starting on background thread.");
                return KamiToolKitLibrary.InitializeAsync(PluginInterface, cancellationToken: cancellationToken);
            }, CancellationToken.None).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            await Framework.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                highlighter = new NativeEquipmentHighlighter(this);
                mainWindow = new NativeMainWindow(this)
                {
                    InternalName = "SuitKingNative", Title = "套装之王 SuitKing", Size = new(760, 520),
                };
                QualityPreview = new QualityPreviewWindow(this) { Title = "处理品质冲突", InternalName = "SuitKingQualityPreview" };
                DeliveryPreview = new ExpertDeliveryPreviewWindow(this) { Title = "筹备稀有品", InternalName = "SuitKingDeliveryPreview", Size = new(660, 480) };
                Delivery = new ExpertDeliveryPreviewController(this);
                Delivery.Initialize();
                CommandsAdd(CommandName);
                CommandsAdd("/sking");
                PluginInterface.UiBuilder.OpenMainUi += OpenMainUi;
                Framework.Update += OnFrameworkUpdate;
                ipc = new SuitKingIpc(this);
                ipc.Register();
                Log.Information("SuitKing native initialization complete (API {ApiLevel}).", PluginInterface.Manifest.DalamudApiLevel);
            });
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            Log.Information("SuitKing native initialization cancelled.");
            if (!coldStart) throw;
        }
        catch (Exception exception) when (coldStart)
        {
            Log.Error(exception, "SuitKing deferred native initialization failed; unload the plugin before retrying.");
        }
    }

    private void CommandsAdd(string command) => CommandManager.AddHandler(command,
        new CommandInfo(OnCommand) { HelpMessage = "打开或关闭套装之王套装装备列表。" });

    public async ValueTask DisposeAsync()
    {
        // Cancellation and native registration share the Framework thread. Awaiting below never blocks it.
        await Framework.Run(() =>
        {
            lock (initializationLock)
            {
                isDisposing = true;
                initializationCancellation?.Cancel();
            }
        });
        if (initializationTask is not null)
        {
            try { await initializationTask; }
            catch (OperationCanceledException) { }
            catch (Exception exception) { Log.Error(exception, "SuitKing initialization failed before unload."); }
        }
        await Framework.Run(() =>
        {
            ipc?.Dispose();
            ipc = null;
            if (Completion.IsRunning) Completion.Stop("插件已禁用。");
            if (CabinetStore.IsRunning) CabinetStore.Stop("插件已禁用。");
            if (Quality.IsRunning) Quality.Stop("插件已禁用。");
            if (Creation.IsRunning) Creation.Stop("插件已禁用。");
            Delivery?.Dispose();
            highlighter?.Dispose();
            Framework.Update -= OnFrameworkUpdate;
            mainWindow?.Close();
            QualityPreview?.Close();
            DeliveryPreview?.Close();
            PluginInterface.UiBuilder.OpenMainUi -= OpenMainUi;
            CommandManager.RemoveHandler(CommandName);
            CommandManager.RemoveHandler("/sking");
        });
        // NativeAddon.DisposeAsync checks the retained native allocation each frame until teardown.
        if (mainWindow is not null) await mainWindow.DisposeAsync().ConfigureAwait(false);
        if (QualityPreview is not null) await QualityPreview.DisposeAsync().ConfigureAwait(false);
        if (DeliveryPreview is not null) await DeliveryPreview.DisposeAsync().ConfigureAwait(false);
        if (toolkitStarted) await KamiToolKitLibrary.DisposeAsync().ConfigureAwait(false);
        initializationCancellation?.Dispose();
        Inventory.Clear();
    }

    private bool IsVisible(string name)
    {
        var addon = GameGui.GetAddonByName(name);
        return !addon.IsNull && addon.IsReady && addon.IsVisible;
    }

    private void OnFrameworkUpdate(IFramework framework)
    {
        Delivery.Tick();
        var contentId = Player.ContentId;
        if (contentId != characterId)
        {
            characterId = contentId;
            Inventory.Clear();
            nextScan = 0;
            IsDresserOpen = false;
            IsCabinetOpen = false;
            selectionWasOpen = false;
            mainWindow.Close();
        }
        var selectionOpen = contentId != 0 && IsVisible(SelectionAddonName);
        var open = contentId != 0 && (IsVisible(DresserAddonName) || selectionOpen);
        var cabinetOpen = contentId != 0 && (IsVisible("Cabinet") || IsVisible("CabinetWithdraw"));
        if (open != IsDresserOpen || cabinetOpen != IsCabinetOpen)
        {
            IsDresserOpen = open;
            IsCabinetOpen = cabinetOpen;
            if (Completion.IsRunning) Completion.Stop("收纳界面已切换。");
            if (CabinetStore.IsRunning) CabinetStore.Stop("收纳界面已切换。");
            var qualityTransition = Quality.IsRunning && Quality.AcceptsContextTransition(open, cabinetOpen);
            if (Quality.IsRunning && !qualityTransition) Quality.Stop("收纳界面已切换。");
            if (Creation.IsRunning) Creation.Stop("收纳界面已切换。");
            QualityPreview.Close();
            if (open || cabinetOpen) mainWindow.OpenOnCompletable();
            else
            {
                // Keep Stop available while our quality job temporarily leaves the dresser.
                if (!qualityTransition) mainWindow.Close();
                highlighter?.Restore();
            }
            Inventory.Clear();
            nextScan = 0;
        }
        if (selectionOpen && !selectionWasOpen && !cabinetOpen)
        {
            mainWindow.OpenOnCompletable();
            nextScan = 0;
        }
        selectionWasOpen = selectionOpen;
        mainWindow.TickPendingOpen();
        Completion.Tick();
        CabinetStore.Tick();
        Quality.Tick();
        Creation.Tick();
        if (!(open || cabinetOpen) || Environment.TickCount64 < nextScan)
            return;
        nextScan = Environment.TickCount64 + 1000;
        try
        {
            Inventory.Refresh(!cabinetOpen);
            lastError = null;
        }
        catch (Exception exception)
        {
            Inventory.Fail("读取失败，请查看 /xllog 中的 SuitKing 报错。");
            nextScan = Environment.TickCount64 + 5000;
            if (lastError != exception.Message)
                Log.Error(exception, "SuitKing could not read outfit equipment.");
            lastError = exception.Message;
        }
    }

    internal void RequestRefresh() => nextScan = 0;
    internal void SetHideGearsetItems(bool value)
    {
        if (Config.HideGearsetItems == value) return;
        Config.HideGearsetItems = value;
        SaveConfiguration();
    }

    internal void SaveConfiguration() => PluginInterface.SavePluginConfig(Config);
    private void OnCommand(string command, string args) => QueueWindowAction(window =>
    {
        if (window.IsOpen && !window.IsClosing) window.Close();
        else window.OpenOnCompletable();
    });

    private void OpenMainUi() => QueueWindowAction(window => window.OpenOnCompletable());

    private void QueueWindowAction(Action<NativeMainWindow> action)
    {
        // UiBuilder events may run on the render thread. Native nodes belong to the game thread.
        _ = Framework.Run(() =>
        {
            if (isDisposing || mainWindow is null) return;
            try { action(mainWindow); }
            catch (Exception exception) { Log.Error(exception, "SuitKing native window action failed."); }
        });
    }
}