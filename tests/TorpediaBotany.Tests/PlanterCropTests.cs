namespace TorpediaBotany.Tests;

public sealed class PlanterCropTests
{
    [Test]
    [Arguments(0f, 6, -1)]
    [Arguments(0.01f, 6, 0)]
    [Arguments(0.16f, 6, 0)]
    [Arguments(0.17f, 6, 1)]
    [Arguments(0.5f, 6, 3)]
    [Arguments(0.99f, 6, 5)]
    [Arguments(1f, 6, 5)]
    [Arguments(0.49f, 2, 0)]
    [Arguments(0.5f, 2, 1)]
    public async Task StageIndex_splits_a_growth_evenly_between_the_stages_a_crop_has(float grown, int stages, int expected)
    {
        await Assert.That(Planter.StageIndex(grown, stages)).IsEqualTo(expected);
    }

    [Test]
    [Arguments(false, "Potatoes", true)]
    [Arguments(false, "Oranges", true)]
    [Arguments(true, "Potatoes", true)]
    [Arguments(true, "Oranges", false)]
    public async Task Grows_leaves_oranges_out_of_a_planter_that_draws_no_power(bool noPowerDraw, string product, bool expected)
    {
        await Assert.That(new PlanterDef { NoPowerDraw = noPowerDraw }.Grows(product)).IsEqualTo(expected);
    }
}
