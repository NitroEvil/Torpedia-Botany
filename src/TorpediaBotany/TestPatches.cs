#if DEBUG
using HarmonyLib;
using Torpedia;
using Torpedia.Ui;

namespace TorpediaBotany;

[HarmonyPatch(typeof(ManufacturingDevice), nameof(ManufacturingDevice.ProduceOutputs))]
internal static class TraceHarvest
{
    private static void Postfix(ManufacturingDevice __instance)
    {
        if (__instance is Planter planter)
        {
            TestCommands.Say("trace: harvest " + TestCommands.Describe(planter));
        }
    }
}

[HarmonyPatch(typeof(GameToasts), nameof(GameToasts.BenchOutOfIngredients))]
internal static class TraceBenchStopped
{
    private static void Prefix(Structure bench, string product, ThingDef? missing)
    {
        if (bench is Planter)
        {
            TestCommands.Say($"trace: bench stopped making {product} missing={missing?.Id ?? "none"}");
        }
    }
}

// The popup would block every load after a rebuild.
[HarmonyPatch("Torpedia.Ui.ModsChangedPopup", "OpenIfChanged")]
internal static class LoadPastChangedMods
{
    private static bool Prefix(ref bool __result)
    {
        __result = false;
        return false;
    }
}
#endif
