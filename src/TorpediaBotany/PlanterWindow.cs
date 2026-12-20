using Brutal.ImGuiApi;
using Brutal.Numerics;
using Torpedia.Ui;

namespace TorpediaBotany;

/// <summary>
/// Shown for a selected planter in place of the crafting window (see <see cref="PlanterWindowInPlaceOfCrafting"/>):
/// the crafting window's own body with the growth status under it. A powered planter's body has the job queue and
/// is as wide as the crafting window; a hand-planted planter's is the top strip alone (see
/// <see cref="StripOnlyForHandPlanted"/>) and narrower. Each kind has its own window, so neither changes width.
/// </summary>
internal sealed class PlanterWindow : HudWindow, IStaticWindow
{
    private static PlanterWindow? _powered;

    private static PlanterWindow? _plantedByHand;

    private Planter? _planter;

    private float _drawnHeight;

    private PlanterWindow(string id, float width)
        : base(id, string.Empty, new float2(width, 150f), resizable: false, HudDock.Left, bottomDockAllowed: false, 4, defaultOpen: true)
    {
        Scrollbar = false;
    }

    public override bool IsShown => Show && _planter is not null && _planter;

    protected override bool TitleChrome => true;

    protected override bool RemembersOpen => false;

    protected override float2 DesignSize => new(base.DesignSize.X, MeasuredDesignHeight > 0f ? MeasuredDesignHeight : base.DesignSize.Y);

    /// <summary>
    /// Shows the matching window for <paramref name="planter"/>, or hides both for null. Called every frame.
    /// </summary>
    public static void Present(Planter? planter)
    {
        _powered ??= new PlanterWindow("TorpediaBotany.PoweredPlanterWindow", 880f);
        _plantedByHand ??= new PlanterWindow("TorpediaBotany.PlanterWindow", 560f);
        _powered.ShowFor(planter is { NoPowerDraw: false } ? planter : null);
        _plantedByHand.ShowFor(planter is { NoPowerDraw: true } ? planter : null);
    }

    // The height drawn last frame, so the window fits whatever the job queue holds.
    protected override float MeasureDesignHeight() =>
        _drawnHeight > 0f ? MathF.Ceiling((_drawnHeight + OwnChromeHeight) / UiMetrics.UiScale) : 0f;

    protected override void DrawBody(in HudFrame frame)
    {
        if (_planter is not { } planter || !planter)
        {
            return;
        }
        // The crafting body must start at the top of the window: its headings break onto a new line otherwise.
        ManufacturingUi.DrawBody(planter);
        if (planter.NoPowerDraw && planter.GrowthStatus is { } status)
        {
            TextWidgets.Text(PlanterStatuses.Text(status), TextStyle.Body, PlanterStatuses.Meaning(status));
        }
        _drawnHeight = ImGui.GetCursorPosY() + ImGui.GetStyle().WindowPadding.Y;
    }

    private void ShowFor(Planter? planter)
    {
        if (planter is not null && (object)planter != _planter)
        {
            SetWindowTitle(planter.DisplayName);
            Show = true;
        }
        _planter = planter;
        HudDocks.Register(this);
    }
}
