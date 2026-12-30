namespace TorpediaBotany.Tests;

public sealed class PlanterCropTests
{
    [Test]
    [Arguments("Potatoes", 0f, null)]
    [Arguments("Potatoes", 0.01f, "Sprouts.Potatoes")]
    [Arguments("Potatoes", 0.49f, "Sprouts.Potatoes")]
    [Arguments("Potatoes", 0.5f, "Plants.Potatoes")]
    [Arguments("Oranges", 0f, null)]
    [Arguments("Oranges", 0.25f, "Sprouts.Oranges")]
    [Arguments("Oranges", 0.5f, "Plants.Oranges")]
    [Arguments("Oranges", 1f, "Plants.Oranges")]
    [Arguments("Seaweed", 0.49f, "Sprouts.Seaweed")]
    [Arguments("Rice", 0.5f, "Plants.Rice")]
    public async Task StageSprite_names_the_overlay_for_the_crop_and_progress(string product, float grown, string? expected)
    {
        await Assert.That(Planter.StageSprite(product, grown)).IsEqualTo(expected);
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
