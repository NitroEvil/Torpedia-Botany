using TorpediaML;

namespace TorpediaBotany;

public sealed class BotanyMod : ITorpediaMod
{
    public void OnLoad(ModContext context)
    {
        context.RegisterDefTag("Planter", typeof(PlanterDef));
        context.Harmony.PatchAll(typeof(BotanyMod).Assembly);
    }
}
