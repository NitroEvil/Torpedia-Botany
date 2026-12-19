using Torpedia;

namespace TorpediaBotany.Tests;

public sealed class PotatoGrowthTimeTests
{
    [Fact]
    public void Apply_sets_the_potato_recipe_to_the_hours_in_game_seconds()
    {
        CraftingInfo potatoes = new() { TimeSec = 2880f };
        CraftingInfo other = new() { TimeSec = 100f };
        ManufacturingTask.AllManufacturingRecipes["Potatoes"] = potatoes;
        ManufacturingTask.AllManufacturingRecipes["Other"] = other;
        try
        {
            PotatoGrowthTime.Apply(24);

            Assert.Equal(1440f, potatoes.TimeSec);
            Assert.Equal(100f, other.TimeSec);
        }
        finally
        {
            ManufacturingTask.AllManufacturingRecipes.Remove("Potatoes");
            ManufacturingTask.AllManufacturingRecipes.Remove("Other");
        }
    }
}
