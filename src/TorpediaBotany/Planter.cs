using Torpedia;
using Torpedia.Rendering;
using Torpedia.Rendering.Lighting;
using Torpedia.Util;

namespace TorpediaBotany;

/// <summary>
/// A crafting bench that needs no operator (see <see cref="PlanterIsOperated"/>): progress advances at the
/// def's WorkSpeed on every device tick while nothing blocks growth. A powered planter takes jobs like any
/// bench and is switched on and off like one. A planter that draws no power takes no jobs; the player has a
/// potato planted by hand, which queues one growth.
/// </summary>
public sealed class Planter : ManufacturingDevice
{
    public Planter(PlanterDef def)
        : base(def)
    {
        PlanterDef = def;
    }

    public PlanterDef PlanterDef { get; }

    public GrowthBlocker Blocker => PlanterDef.NeedsDaylight
        ? !IsDay() ? GrowthBlocker.Night
        : IsBodyInOpenSea ? GrowthBlocker.UnderWater
        : !IsOpenToSky() ? GrowthBlocker.NoSky
        : GrowthBlocker.None
        : !IsOn ? GrowthBlocker.SwitchedOff
        : !IsOnAndPowered ? GrowthBlocker.NoPower
        : GrowthBlocker.None;

    public bool CanGrow => Blocker == GrowthBlocker.None;

    /// <summary>
    /// Game time left on the growth under way, such as "21h 20m left". Progress is in game seconds, and a game
    /// second is one minute on the game clock.
    /// </summary>
    public string TimeLeft
    {
        get
        {
            int minutes = (int)MathF.Ceiling(ProcessTime - CurrentProgress);
            return $"{minutes / 60}h {minutes % 60}m left";
        }
    }

    public PlanterStatus GrowthStatus => PlanterStatuses.Select(TaskCount > 0, NoPowerDraw, IsStocked, Blocker, FirstInput() is not null);

    /// <summary>
    /// No growth under way because every job is Until and the stock has reached it.
    /// </summary>
    private bool IsStocked => CurrentManufacturingTask is null && AvailableManufacturingTasks.TrueForAll(task =>
        task.Mode == ManufacturingMode.UntilStocked && StockOnVessel(KeyHash.Make(task.PrefabName)) >= task.Count);

    public override void Initialise()
    {
        base.Initialise();
        ShowStage();
    }

    public override void OnFinishedLoading()
    {
        base.OnFinishedLoading();
        ShowStage();
    }

    public override bool OnDeviceTick()
    {
        bool running = base.OnDeviceTick();
        ShowStage();
        return running;
    }

    /// <summary>
    /// Hides the operator entries, since a planter works without crew. On a planter that draws no power,
    /// <see cref="Interaction.AddFuel"/> (labelled "Plant potato", see <see cref="PlantPotatoLabel"/>) is how
    /// the player starts one growth: offered while it has no job, disabled when no potato is aboard.
    /// </summary>
    public override InteractionResult OnInteraction(InteractionObject interaction, bool doInteraction = false)
    {
        switch (interaction.Interaction)
        {
            case Interaction.Operate or Interaction.Assign or Interaction.Unassign:
                return InteractionResult.Hide;
            case Interaction.AddFuel when NoPowerDraw:
                if (TaskCount > 0)
                {
                    return InteractionResult.Hide;
                }
                // A hand-planted planter grows only potatoes, and a potato is its own seed.
                if (StockOnVessel(KeyHash.Make(Recipes[0])) == 0)
                {
                    return InteractionResult.Disabled(DisabledReasonKind.NotEnoughResources, this);
                }
                if (doInteraction)
                {
                    AddTask();
                    SetActive(AvailableManufacturingTasks[0].TaskId, true);
                }
                return InteractionResult.Enabled;
            default:
                return base.OnInteraction(interaction, doInteraction);
        }
    }

    protected override bool TryFuelProgress() => CanGrow;

    protected override bool IsStalled => !CanGrow;

    protected override CraftStatus StalledStatus => Blocker == GrowthBlocker.NoPower ? CraftStatus.NeedsPower : CraftStatus.Paused;

    /// <summary>
    /// The overlay sprite for a growth of <paramref name="product"/> that is <paramref name="grown"/> of the way
    /// done: "Sprouts.{product}" for the first half, "Plants.{product}" after, none before it starts.
    /// </summary>
    internal static string? StageSprite(string product, float grown) =>
        grown <= 0f ? null : $"{(grown < 0.5f ? "Sprouts" : "Plants")}.{product}";

    /// <summary>
    /// Shows the one overlay for the growth under way and hides every other "Sprouts." and "Plants." sprite.
    /// </summary>
    private void ShowStage()
    {
        if (Sprites is not { } sprites || ThingDef?.HandleNames is not { } names)
        {
            return;
        }
        string? shown = CurrentManufacturingTask is { } task ? StageSprite(task.PrefabName, GetTimeRatio()) : null;
        for (int i = 0; i < names.Length && i < sprites.Length; i++)
        {
            if (names[i] is { } name && (name.StartsWith("Sprouts.", StringComparison.Ordinal) || name.StartsWith("Plants.", StringComparison.Ordinal)))
            {
                sprites[i].Enabled = string.Equals(name, shown, StringComparison.Ordinal);
            }
        }
    }

    private static bool IsDay()
    {
        SunSettingsDef sun = SunSettingsDef.Current;
        return SunPath.IsUp(SunPath.DayT(Clock.Instance.CurrentDaylightRatio, sun.RiseHour, sun.SetHour));
    }

    private bool IsOpenToSky()
    {
        if (Parent is not { } grid)
        {
            return false;
        }
        int x = LocalGridCoord.X;
        return Sky.IsOpen(LocalGridCoord.Y, (int)grid.GridSize.Y, y =>
        {
            LocalGridCoord cell = new(x, y);
            return grid.Exists<Hull>(cell) || grid.IsRoom(cell);
        });
    }
}
