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
/// The one status line the planter window shows.
/// </summary>
public enum PlanterStatus
{
    NoJob,
    Empty,
    Stocked,
    WaitingForPotato,
    Growing,
    SwitchedOff,
    NoPower,
    Night,
    UnderWater,
    NoSky,
}

internal static class PlanterStatuses
{
    /// <summary>
    /// With no job, a planter that is planted by hand is Empty and any other has No job. Jobs that wait for stock
    /// to drop are Stocked. Otherwise a blocker wins over a missing seed, because a seed that arrives would not
    /// grow either.
    /// </summary>
    public static PlanterStatus Select(bool hasJob, bool plantedByHand, bool stocked, GrowthBlocker blocker, bool hasSeed) => (hasJob, blocker, hasSeed) switch
    {
        (false, _, _) => plantedByHand ? PlanterStatus.Empty : PlanterStatus.NoJob,
        _ when stocked => PlanterStatus.Stocked,
        (_, GrowthBlocker.SwitchedOff, _) => PlanterStatus.SwitchedOff,
        (_, GrowthBlocker.NoPower, _) => PlanterStatus.NoPower,
        (_, GrowthBlocker.Night, _) => PlanterStatus.Night,
        (_, GrowthBlocker.UnderWater, _) => PlanterStatus.UnderWater,
        (_, GrowthBlocker.NoSky, _) => PlanterStatus.NoSky,
        (_, _, false) => PlanterStatus.WaitingForPotato,
        _ => PlanterStatus.Growing,
    };

    public static string Text(PlanterStatus status) => status switch
    {
        PlanterStatus.NoJob => "No job",
        PlanterStatus.Empty => "Empty: plant a potato",
        PlanterStatus.Stocked => "Stocked",
        PlanterStatus.WaitingForPotato => "Waiting for a potato",
        PlanterStatus.Growing => "Growing",
        PlanterStatus.SwitchedOff => "Switched off",
        PlanterStatus.NoPower => "Paused: no power",
        PlanterStatus.Night => "Paused: night",
        PlanterStatus.UnderWater => "Paused: under water",
        _ => "Paused: not open to the sky",
    };

    /// <summary>
    /// Colours the status the way the crafting window colours a job's status.
    /// </summary>
    public static TextColourId Meaning(PlanterStatus status) => status switch
    {
        PlanterStatus.NoJob or PlanterStatus.Empty or PlanterStatus.Stocked => TextColourId.Dim,
        PlanterStatus.WaitingForPotato or PlanterStatus.SwitchedOff => TextColourId.Warning,
        PlanterStatus.Growing => TextColourId.Good,
        _ => TextColourId.Bad,
    };
}
