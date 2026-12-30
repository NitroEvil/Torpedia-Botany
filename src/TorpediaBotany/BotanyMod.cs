using TorpediaML;

namespace TorpediaBotany;

public sealed class BotanyMod : ITorpediaMod
{
    public void OnLoad(ModContext context)
    {
        context.RegisterDefTag("Planter", typeof(PlanterDef));
        context.RegisterDefTag("StackedVitamins", typeof(StackedVitaminsDef));
        GrowthTime.PotatoHours = context.Settings.Slider("potatoGrowthHours", "Potato growth time (hours)", defaultValue: 48, min: 1, max: 168);
        GrowthTime.PotatoHours.Changed += hours => GrowthTime.Apply("Potatoes", hours);
        GrowthTime.OrangeHours = context.Settings.Slider("orangeGrowthHours", "Orange growth time (hours)", defaultValue: 72, min: 1, max: 168);
        GrowthTime.OrangeHours.Changed += hours => GrowthTime.Apply("Oranges", hours);
        GrowthTime.RiceHours = context.Settings.Slider("riceGrowthHours", "Rice growth time (hours)", defaultValue: 72, min: 1, max: 168);
        GrowthTime.RiceHours.Changed += hours => GrowthTime.Apply("Rice", hours);
        GrowthTime.SeaweedHours = context.Settings.Slider("seaweedGrowthHours", "Seaweed growth time (hours)", defaultValue: 24, min: 1, max: 168);
        GrowthTime.SeaweedHours.Changed += hours => GrowthTime.Apply("Seaweed", hours);
        context.Harmony.PatchAll(typeof(BotanyMod).Assembly);
#if DEBUG
        TestCommands.Register(this);
#endif
    }
}
