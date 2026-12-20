using Torpedia.Ui;

namespace TorpediaBotany;

/// <summary>
/// What stops a planter growing right now.
/// </summary>
public enum GrowthBlocker
{
    None,
    SwitchedOff,
    NoPower,
    Night,
    UnderWater,
    NoSky,
}

/// <summary>
/// The status line under a hand-planted planter's strip. A powered planter shows none: its job queue already
/// says what each job is waiting for.
/// </summary>
public enum PlanterStatus
{
    Empty,
    Growing,
    Night,
    UnderWater,
    NoSky,
}

internal static class PlanterStatuses
{
    /// <summary>
    /// With no job the planter is Empty. Otherwise a blocker wins over a missing seed, because a seed that arrives
    /// would not grow either. A missing seed shows no line, because the strip above already names the missing
    /// ingredient.
    /// </summary>
    public static PlanterStatus? Select(bool hasJob, GrowthBlocker blocker, bool hasSeed) => (hasJob, blocker, hasSeed) switch
    {
        (false, _, _) => PlanterStatus.Empty,
        (_, GrowthBlocker.Night, _) => PlanterStatus.Night,
        (_, GrowthBlocker.UnderWater, _) => PlanterStatus.UnderWater,
        (_, GrowthBlocker.NoSky, _) => PlanterStatus.NoSky,
        (_, GrowthBlocker.None, true) => PlanterStatus.Growing,
        _ => null,
    };

    public static string Text(PlanterStatus status) => status switch
    {
        PlanterStatus.Empty => "Empty: plant a potato",
        PlanterStatus.Growing => "Growing",
        PlanterStatus.Night => "Paused: night",
        PlanterStatus.UnderWater => "Paused: under water",
        _ => "Paused: not open to the sky",
    };

    /// <summary>
    /// Colours the status the way the crafting window colours a job's status.
    /// </summary>
    public static TextColourId Meaning(PlanterStatus status) => status switch
    {
        PlanterStatus.Empty => TextColourId.Dim,
        PlanterStatus.Growing => TextColourId.Good,
        _ => TextColourId.Bad,
    };
}
