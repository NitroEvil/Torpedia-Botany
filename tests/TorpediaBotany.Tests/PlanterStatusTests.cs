namespace TorpediaBotany.Tests;

public sealed class PlanterStatusTests
{
    [Test]
    [Arguments(false, GrowthBlocker.Night, false, PlanterStatus.Empty)]
    [Arguments(true, GrowthBlocker.None, false, null)]
    [Arguments(true, GrowthBlocker.None, true, PlanterStatus.Growing)]
    [Arguments(true, GrowthBlocker.Night, false, PlanterStatus.Night)]
    [Arguments(true, GrowthBlocker.UnderWater, true, PlanterStatus.UnderWater)]
    [Arguments(true, GrowthBlocker.NoSky, true, PlanterStatus.NoSky)]
    public async Task Select_picks_one_status(bool hasJob, GrowthBlocker blocker, bool hasSeed, PlanterStatus? expected)
    {
        await Assert.That(PlanterStatuses.Select(hasJob, blocker, hasSeed)).IsEqualTo(expected);
    }
}
