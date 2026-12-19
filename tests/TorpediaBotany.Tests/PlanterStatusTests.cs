namespace TorpediaBotany.Tests;

public sealed class PlanterStatusTests
{
    [Test]
    [Arguments(false, false, false, GrowthBlocker.None, true, PlanterStatus.NoJob)]
    [Arguments(false, false, false, GrowthBlocker.SwitchedOff, false, PlanterStatus.NoJob)]
    [Arguments(false, true, false, GrowthBlocker.Night, false, PlanterStatus.Empty)]
    [Arguments(true, false, false, GrowthBlocker.None, false, PlanterStatus.WaitingForPotato)]
    [Arguments(true, false, false, GrowthBlocker.None, true, PlanterStatus.Growing)]
    [Arguments(true, false, false, GrowthBlocker.SwitchedOff, true, PlanterStatus.SwitchedOff)]
    [Arguments(true, false, false, GrowthBlocker.NoPower, false, PlanterStatus.NoPower)]
    [Arguments(true, true, false, GrowthBlocker.Night, false, PlanterStatus.Night)]
    [Arguments(true, true, false, GrowthBlocker.UnderWater, true, PlanterStatus.UnderWater)]
    [Arguments(true, true, false, GrowthBlocker.NoSky, true, PlanterStatus.NoSky)]
    [Arguments(true, false, true, GrowthBlocker.SwitchedOff, false, PlanterStatus.Stocked)]
    public async Task Select_picks_one_status(bool hasJob, bool plantedByHand, bool stocked, GrowthBlocker blocker, bool hasSeed, PlanterStatus expected)
    {
        await Assert.That(PlanterStatuses.Select(hasJob, plantedByHand, stocked, blocker, hasSeed)).IsEqualTo(expected);
    }
}
