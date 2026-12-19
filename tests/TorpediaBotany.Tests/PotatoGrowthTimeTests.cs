using Torpedia;

namespace TorpediaBotany.Tests;

public sealed class PotatoGrowthTimeTests
{
    [Test]
    public async Task Apply_sets_the_potato_recipe_to_the_hours_in_game_seconds()
    {
        CraftingInfo potatoes = new() { TimeSec = 2880f };
        CraftingInfo other = new() { TimeSec = 100f };
        ManufacturingTask.AllManufacturingRecipes["Potatoes"] = potatoes;
        ManufacturingTask.AllManufacturingRecipes["Other"] = other;
        try
        {
            PotatoGrowthTime.Apply(24);

            await Assert.That(potatoes.TimeSec).IsEqualTo(1440f);
            await Assert.That(other.TimeSec).IsEqualTo(100f);
        }
        finally
        {
            ManufacturingTask.AllManufacturingRecipes.Remove("Potatoes");
            ManufacturingTask.AllManufacturingRecipes.Remove("Other");
        }
    }
}
