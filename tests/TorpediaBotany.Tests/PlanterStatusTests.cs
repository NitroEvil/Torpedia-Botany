namespace TorpediaBotany.Tests;

public sealed class PlanterStatusTests
{
    [Theory]
    [InlineData(false, false, false, GrowthBlocker.None, true, PlanterStatus.NoJob)]
    [InlineData(false, false, false, GrowthBlocker.SwitchedOff, false, PlanterStatus.NoJob)]
    [InlineData(false, true, false, GrowthBlocker.Night, false, PlanterStatus.Empty)]
    [InlineData(true, false, false, GrowthBlocker.None, false, PlanterStatus.WaitingForPotato)]
    [InlineData(true, false, false, GrowthBlocker.None, true, PlanterStatus.Growing)]
    [InlineData(true, false, false, GrowthBlocker.SwitchedOff, true, PlanterStatus.SwitchedOff)]
    [InlineData(true, false, false, GrowthBlocker.NoPower, false, PlanterStatus.NoPower)]
    [InlineData(true, true, false, GrowthBlocker.Night, false, PlanterStatus.Night)]
    [InlineData(true, true, false, GrowthBlocker.UnderWater, true, PlanterStatus.UnderWater)]
    [InlineData(true, true, false, GrowthBlocker.NoSky, true, PlanterStatus.NoSky)]
    [InlineData(true, false, true, GrowthBlocker.SwitchedOff, false, PlanterStatus.Stocked)]
    public void Select_picks_one_status(bool hasJob, bool plantedByHand, bool stocked, GrowthBlocker blocker, bool hasSeed, PlanterStatus expected) =>
        Assert.Equal(expected, PlanterStatuses.Select(hasJob, plantedByHand, stocked, blocker, hasSeed));
}
