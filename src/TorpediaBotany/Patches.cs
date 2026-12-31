using System.Reflection;
using System.Reflection.Emit;
using Brutal.Numerics;
using HarmonyLib;
using Torpedia;
using Torpedia.Animation;
using Torpedia.App;
using Torpedia.Data;
using Torpedia.ModSystem;
using Torpedia.Rendering;
using Torpedia.Rendering.Lighting;
using Torpedia.Tasks;
using Torpedia.Ui;
using Torpedia.Util;
using TorpediaML;

namespace TorpediaBotany;

/// <summary>
/// A planter with a growth under way counts as operated, so the base bench tick runs its recipe without crew.
/// An idle planter does not, so it takes no heat or wear and reports no work.
/// </summary>
[HarmonyPatch(typeof(ManufacturingDevice), nameof(ManufacturingDevice.IsOperated), MethodType.Getter)]
internal static class PlanterIsOperated
{
    private static void Postfix(ManufacturingDevice __instance, ref bool __result) =>
        __result |= __instance is Planter { CurrentManufacturingTask: not null };
}

/// <summary>
/// A bench asks haulers for its ingredients times the crafts left, which in Forever mode is every one aboard.
/// A planter asks for one growth's worth at a time in every mode.
/// </summary>
[HarmonyPatch(typeof(ManufacturingDevice), nameof(ManufacturingDevice.GatherWanted))]
internal static class OneSeedPerGrowth
{
    private static void Postfix(ManufacturingDevice __instance, KeyHash defHash, ref int __result)
    {
        if (__instance is not Planter || __result <= 0)
        {
            return;
        }
        int perGrowth = 0;
        foreach (CraftingIngredient ingredient in __instance.CraftingInfo.IngredientsView)
        {
            if (ingredient.Def.Hash == defHash)
            {
                perGrowth += ingredient.Quantity;
            }
        }
        __result = Math.Min(__result, Math.Max(0, perGrowth - __instance.CountStored(defHash)));
    }
}

/// <summary>
/// Leaves out of a planter the crops it does not grow (see <see cref="PlanterDef.Grows"/>). Both public overloads
/// are patched, so the recipe list, a job under way, the Codex and search agree.
/// </summary>
[HarmonyPatch]
internal static class PlanterCrops
{
    private static IEnumerable<MethodBase> TargetMethods() =>
    [
        AccessTools.Method(typeof(ManufacturingDeviceDef), nameof(ManufacturingDeviceDef.Makes), [typeof(ItemDef)]),
        AccessTools.Method(typeof(ManufacturingDeviceDef), nameof(ManufacturingDeviceDef.Makes), [typeof(CraftingInfo)]),
    ];

    private static void Postfix(ManufacturingDeviceDef __instance, object __0, ref bool __result)
    {
        if (__result && __instance is PlanterDef planter)
        {
            __result = planter.Grows(__0 switch { ItemDef item => item.Id, CraftingInfo recipe => recipe.PrefabName, _ => null });
        }
    }
}

/// <summary>
/// Labels a hand-planted planter's <see cref="Interaction.AddFuel"/> entry "Plant potato".
/// </summary>
[HarmonyPatch(typeof(GameStrings), nameof(GameStrings.FindGameStringFromEnum))]
internal static class PlantPotatoLabel
{
    private static readonly GameString _plantPotato = GameString.GetOrCreate("Botany.PlantPotato", "Plant potato");

    private static void Postfix(Interaction interaction, IInteractionTarget thing, ref GameString __result)
    {
        if (interaction == Interaction.AddFuel && thing is Planter { NoPowerDraw: true })
        {
            __result = _plantPotato;
        }
    }
}

/// <summary>
/// The bench hover tooltip and the crafting body's "Now making" bar label progress as a percentage; for a planter
/// they show <see cref="Planter.TimeLeft"/>. Both methods take the bench as their first argument.
/// </summary>
[HarmonyPatch]
internal static class PlanterProgressText
{
    private static IEnumerable<MethodBase> TargetMethods() =>
    [
        AccessTools.Method(typeof(ManufacturingUi), nameof(ManufacturingUi.DrawCraftRow)),
        AccessTools.Method(typeof(ManufacturingUi), "DrawNowMaking"),
    ];

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo percent = typeof(SpanBuilder).GetMethods()
            .Single(method => method.Name == nameof(SpanBuilder.AppendTemplate) && method.GetGenericArguments().Length == 1 && method.GetParameters().Length == 3 && method.GetParameters()[1].ParameterType.IsGenericParameter)
            .MakeGenericMethod(typeof(int));
        foreach (CodeInstruction instruction in instructions)
        {
            if (instruction.Calls(percent))
            {
                yield return new CodeInstruction(OpCodes.Ldarg_0);
                yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(PlanterProgressText), nameof(AppendProgress)));
                continue;
            }
            yield return instruction;
        }
    }

    private static void AppendProgress(ref SpanBuilder builder, ReadOnlySpan<char> template, int value, ReadOnlySpan<char> format, ManufacturingDevice device)
    {
        if (device is Planter planter)
        {
            builder.Append(planter.TimeLeft);
        }
        else
        {
            builder.AppendTemplate(template, value, format);
        }
    }
}

/// <summary>
/// Every crafting window presentation passes through here; a planter gets the planter window instead.
/// </summary>
[HarmonyPatch(typeof(ManufacturingUi), "Present")]
internal static class PlanterWindowInPlaceOfCrafting
{
    private static void Prefix(ref Thing? subject)
    {
        PlanterWindow.Present(subject as Planter);
        if (subject is Planter)
        {
            subject = null;
        }
    }
}

/// <summary>
/// A hand-planted planter's window is the top strip of the crafting body (input, now making, output) without the
/// job queue: the body returns straight after drawing the strip for one.
/// </summary>
[HarmonyPatch(typeof(ManufacturingUi), nameof(ManufacturingUi.DrawBody))]
internal static class StripOnlyForHandPlanted
{
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        MethodInfo drawStrip = AccessTools.Method(typeof(ManufacturingUi), "DrawStrip");
        foreach (CodeInstruction instruction in instructions)
        {
            yield return instruction;
            if (instruction.Calls(drawStrip))
            {
                Label queue = generator.DefineLabel();
                yield return new CodeInstruction(OpCodes.Ldarg_0);
                yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(StripOnlyForHandPlanted), nameof(StripOnly)));
                yield return new CodeInstruction(OpCodes.Brfalse, queue);
                yield return new CodeInstruction(OpCodes.Ret);
                yield return new CodeInstruction(OpCodes.Nop) { labels = [queue] };
            }
        }
    }

    private static bool StripOnly(ManufacturingDevice device) => device is Planter { NoPowerDraw: true };
}

/// <summary>
/// While a bench has a job, it moves an output that is also an ingredient back into its inputs, and puts out any
/// output that is not the job's product to be stowed. A planter keeps a harvest of the crop it is growing in its
/// output slot, apart from the seed its next growth needs; a harvest of another crop is still put out.
/// </summary>
[HarmonyPatch(typeof(ManufacturingDevice), "SettleOutput")]
internal static class HarvestStaysInOutput
{
    private static bool Prefix(ManufacturingDevice __instance)
    {
        if (__instance is not Planter { Output: { } harvest, CraftingInfo: { } recipe } || harvest.DefHash != KeyHash.Make(recipe.PrefabName))
        {
            return true;
        }
        if (harvest.Task != null)
        {
            return false;
        }
        int perGrowth = 0;
        foreach (CraftingIngredient ingredient in recipe.IngredientsView)
        {
            if (ingredient.Def.Hash == harvest.DefHash)
            {
                perGrowth += ingredient.Quantity;
            }
        }
        int seed = Planter.SeedFromHarvest(perGrowth, __instance.CountStored(harvest.DefHash), harvest.Quantity);
        if (seed == harvest.Quantity)
        {
            // The bench moves a whole stack itself.
            return true;
        }
        if (seed > 0 && harvest is Stackable stack)
        {
            __instance.SetInStorage(stack.Split(seed));
        }
        return false;
    }
}

/// <summary>
/// Removing the job a bench is working on leaves its progress behind, and the next job would start from it. A planter
/// left without a job starts its next growth from nothing.
/// </summary>
[HarmonyPatch(typeof(ManufacturingTask), nameof(ManufacturingTask.RemoveManufacturingTask))]
internal static class RemovedJobLosesItsProgress
{
    private static void Postfix(ManufacturingTask? task)
    {
        if (task?.ManufacturingDevice is Planter { CurrentManufacturingTask: null } planter)
        {
            planter.CurrentProgress = 0f;
        }
    }
}

/// <summary>
/// A finished craft credits <c>Operator.Persona</c> with a crafting stat; a planter has no operator, so the
/// credit is skipped when there is none.
/// </summary>
[HarmonyPatch(typeof(ManufacturingDevice), nameof(ManufacturingDevice.OnDeviceTick))]
internal static class CraftStatWithoutOperator
{
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo persona = AccessTools.PropertyGetter(typeof(Human), nameof(Human.Persona));
        MethodInfo addStat = AccessTools.Method(typeof(Persona), nameof(Persona.AddToCurrentStatValue));
        foreach (CodeInstruction instruction in instructions)
        {
            if (instruction.Calls(persona))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = AccessTools.Method(typeof(CraftStatWithoutOperator), nameof(PersonaOf));
            }
            else if (instruction.Calls(addStat))
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = AccessTools.Method(typeof(CraftStatWithoutOperator), nameof(AddStat));
            }
            yield return instruction;
        }
    }

    private static Persona? PersonaOf(Human? human) => human is null ? null : human.Persona;

    private static bool AddStat(Persona? persona, RequirementStat stat, float amount) =>
        persona is not null && persona.AddToCurrentStatValue(stat, amount);
}

/// <summary>
/// Stages a grow light for every planter that has one and is on and powered.
/// </summary>
[HarmonyPatch(typeof(Light2DSystem), nameof(Light2DSystem.Update))]
internal static class GrowLights
{
    private static void Postfix(Light2DSystem __instance, int frame, Camera2D camera, int tileCountX, int tileCountY)
    {
        floatRect bounds = camera.GetScreenWorldBounds();
        foreach (GridBase grid in GridBaseHandler.AllGridBases)
        {
            if (grid is null)
            {
                continue;
            }
            foreach (ManufacturingDevice device in grid.ManufacturingDevices)
            {
                if (device is not Planter { PlanterDef.GrowLight: { } light, IsDestroying: false, IsVisible: true, IsOnAndPowered: true } planter)
                {
                    continue;
                }
                float2 centre = VesselTilt.For(planter.Transform).ToDrawn(planter.Transform.Position.XY);
                if (LightStaging.Intersects(centre, light.Range, 0f, 360f, bounds))
                {
                    uint colour = ColorHelper.ToPackedAbgr(new float4(light.R, light.G, light.B, 1f));
                    __instance.TryAppendVisible(frame, LightStaging.BuildInstance(
                        centre, light.Range, light.Power, colour, light.Falloff, 0f, 0f, 360f, bounds, tileCountX, tileCountY));
                }
            }
        }
    }
}

/// <summary>
/// Crew low on vitamin C take <see cref="StackedVitamins"/> as they would the game's vitamins.
/// </summary>
[HarmonyPatch(typeof(Human), "IsVitaminCSource")]
internal static class StackedVitaminsAreTaken
{
    private static void Postfix(Item item, ref bool __result) =>
        __result |= item is StackedVitamins && FoodMatrix.MayUseForVitaminC(item.ThingDef);
}

/// <summary>
/// Lists <see cref="StackedVitaminsDef"/> among the vitamin sources, after the foods as the game's vitamins are, so
/// the food matrix can allow or block them.
/// </summary>
[HarmonyPatch(typeof(FoodMatrix), nameof(FoodMatrix.Load))]
internal static class StackedVitaminsInFoodMatrix
{
    private static readonly Action<ItemDef> _addVitaminSource =
        AccessTools.MethodDelegate<Action<ItemDef>>(AccessTools.Method(typeof(FoodMatrix), "AddVitaminSource"));

    private static readonly AccessTools.FieldRef<bool[]> _vitaminBlocked =
        AccessTools.StaticFieldRefAccess<bool[]>(AccessTools.Field(typeof(FoodMatrix), "_vitaminBlocked"));

    private static void Postfix(DefDatabase defs)
    {
        foreach (ThingDef def in defs.All<ThingDef>())
        {
            if (def is StackedVitaminsDef vitamins)
            {
                _addVitaminSource(vitamins);
            }
        }
        _vitaminBlocked() = new bool[FoodMatrix.VitaminSources.Length];
    }
}

/// <summary>
/// Crew taking <see cref="StackedVitamins"/> play the eat animation, as for the game's vitamins.
/// </summary>
[HarmonyPatch(typeof(CharacterActivityResolver), nameof(CharacterActivityResolver.FromTask))]
internal static class StackedVitaminsAnimation
{
    private static void Postfix(ITask? task, ref CharacterActivity __result)
    {
        if (__result == CharacterActivity.Idle && task is IWorkPhase { IsWorking: true } and UseItemTask { Target: StackedVitamins })
        {
            __result = CharacterActivity.Eat;
        }
    }
}

/// <summary>
/// Sets each crop's recipe to the player's growth time once the game has built its recipes, and again whenever the
/// player changes it.
/// </summary>
[HarmonyPatch(typeof(ManufacturingTask), nameof(ManufacturingTask.GenerateManufacturingList))]
internal static class GrowthTime
{
    internal static ModSetting<int> PotatoHours = null!;

    internal static ModSetting<int> OrangeHours = null!;

    internal static ModSetting<int> RiceHours = null!;

    internal static ModSetting<int> SeaweedHours = null!;

    private static void Postfix()
    {
        Apply("Potatoes", PotatoHours.Value);
        Apply("Oranges", OrangeHours.Value);
        Apply("Rice", RiceHours.Value);
        Apply("Seaweed", SeaweedHours.Value);
    }

    /// <summary>
    /// A game second is one minute on the game clock. Planters share the recipe table's entry, so a growth under way
    /// takes the new time at once; the Codex reads the def.
    /// </summary>
    internal static void Apply(string crop, int hours)
    {
        float seconds = hours * 60f;
        if (ManufacturingTask.AllManufacturingRecipes.TryGetValue(crop, out CraftingInfo? recipe))
        {
            recipe.TimeSec = seconds;
        }
        if (GameBoot.Defs?.TryFind(crop, out ThingDef? def) == true && def is ItemDef { Crafting: { } crafting })
        {
            crafting.TimeSec = seconds;
        }
    }
}
