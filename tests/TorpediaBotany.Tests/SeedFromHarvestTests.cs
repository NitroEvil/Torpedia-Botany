namespace TorpediaBotany.Tests;

public sealed class SeedFromHarvestTests
{
    [Test]
    [Arguments(1, 0, 4, 1)]
    [Arguments(1, 1, 4, 0)]
    [Arguments(1, 3, 4, 0)]
    [Arguments(1, 0, 1, 1)]
    [Arguments(3, 1, 4, 2)]
    [Arguments(3, 0, 2, 2)]
    [Arguments(0, 0, 4, 0)]
    public async Task SeedFromHarvest_takes_only_what_one_growth_still_lacks(int perGrowth, int stored, int harvest, int expected)
    {
        await Assert.That(Planter.SeedFromHarvest(perGrowth, stored, harvest)).IsEqualTo(expected);
    }
}
