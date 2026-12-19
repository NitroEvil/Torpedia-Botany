using TorpediaML;

namespace TorpediaBotany;

public sealed class BotanyMod : ITorpediaMod
{
    public void OnLoad(ModContext context)
    {
        context.RegisterDefTag("Planter", typeof(PlanterDef));
        PotatoGrowthTime.Hours = context.Settings.Slider("potatoGrowthHours", "Potato growth time (hours)", defaultValue: 48, min: 1, max: 168);
        PotatoGrowthTime.Hours.Changed += PotatoGrowthTime.Apply;
        context.Harmony.PatchAll(typeof(BotanyMod).Assembly);
    }
}
