using Torpedia;

namespace TorpediaBotany.Tests;

public sealed class GrowthTimeTests
{
    // The cases share the game's static recipe table.
    [Test]
    [NotInParallel]
    [Arguments("Potatoes", "Oranges")]
    [Arguments("Oranges", "Potatoes")]
    [Arguments("Rice", "Seaweed")]
    [Arguments("Seaweed", "Rice")]
    public async Task Apply_sets_only_that_crops_recipe_to_the_hours_in_game_seconds(string crop, string other)
    {
        CraftingInfo target = new() { TimeSec = 2880f };
        CraftingInfo untouched = new() { TimeSec = 100f };
        ManufacturingTask.AllManufacturingRecipes[crop] = target;
        ManufacturingTask.AllManufacturingRecipes[other] = untouched;
        try
        {
            GrowthTime.Apply(crop, 24);

            await Assert.That(target.TimeSec).IsEqualTo(1440f);
            await Assert.That(untouched.TimeSec).IsEqualTo(100f);
        }
        finally
        {
            ManufacturingTask.AllManufacturingRecipes.Remove(crop);
            ManufacturingTask.AllManufacturingRecipes.Remove(other);
        }
    }
}
