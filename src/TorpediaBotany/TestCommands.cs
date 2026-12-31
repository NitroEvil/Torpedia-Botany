#if DEBUG
using System.Linq.Expressions;
using System.Reflection;
using Brutal.ImGuiApi.Abstractions;
using Torpedia;
using Torpedia.App;
using Torpedia.Commands;
using Torpedia.Compat;

namespace TorpediaBotany;

/// <summary>
/// Console commands the in-game tests drive the game with.
/// </summary>
internal static class TestCommands
{
    private static GridBase Vessel => GameManager.PlayerGridBase;

    // The newest one, so a tank placed in the test world is used in place of the planter saved there.
    private static Planter? Planter => Vessel.ManufacturingDevices.OfType<Planter>().LastOrDefault(planter => !planter.NoPowerDraw);

    internal static void Say(string text) => Brutal.Logging.DefaultCategory.Log.Info("botany test: " + text, nameof(Say), nameof(TestCommands), 0);

    internal static void Register(object owner)
    {
        foreach (MethodInfo method in typeof(TestCommands).GetMethods(BindingFlags.Static | BindingFlags.NonPublic))
        {
            if (method.GetCustomAttribute<TerminalActionAttribute>() is not null)
            {
                Type type = Expression.GetDelegateType([.. method.GetParameters().Select(parameter => parameter.ParameterType), typeof(void)]);
                GameConsole.Terminal.Register(method.CreateDelegate(type), owner);
            }
        }
    }

    [TerminalAction("botanyplace", "put a finished powered planter or tank in the first room cell the build tool accepts that a power cable reaches: botanyplace <def>")]
    private static void Place(string id)
    {
        StructureDef def = Find<StructureDef>(id);
        for (int y = 0; y < (int)Vessel.GridSize.Y; y++)
        {
            for (int x = 0; x < (int)Vessel.GridSize.X; x++)
            {
                LocalGridCoord cell = new(x, y);
                LocalGridCoord above = new(x, y + 1);
                // Both are two cells high and connect to a cable in either. The starter ship's cables run in the ceiling.
                bool cabled = Vessel.Find<Cable>(cell) is not null || Vessel.Find<Cable>(above) is not null;
                bool cableInCeiling = Vessel.Find<Cable>(new LocalGridCoord(x, y + 2)) is not null;
                bool fits = StructureDef.HasSolidHullBelow(Vessel, cell) && Vessel.IsRoom(cell) && Vessel.IsRoom(above) && def.CanBuild(cell, Vessel, 0f).CanBuild && def.CanBuild(above, Vessel, 0f).CanBuild;
                if ((cabled || cableInCeiling) && fits && ThingCreator.Create(Vessel, cell, def) is Planter planter)
                {
                    if (!cabled)
                    {
                        ThingCreator.Create(Vessel, above, Find<StructureDef>("Cable"));
                    }
                    planter.RefreshConnectedNetworks();
                    planter.IsOn = true;
                    Say("place: built " + Describe(planter));
                    return;
                }
            }
        }
        Say("place: refused, no cabled room cell takes a planter");
    }

    [TerminalAction("botanyjob", "give the powered planter one repeating job and nothing else: botanyjob <crop>")]
    private static void Job(string crop)
    {
        if (Planter is not { } planter)
        {
            Say("job: no planter");
            return;
        }
        int recipe = planter.Recipes.IndexOf(crop);
        if (recipe < 0)
        {
            Say($"job: refused, the planter does not grow '{crop}'");
            return;
        }
        while (planter.TaskCount > 0)
        {
            planter.RemoveTask(planter.AvailableManufacturingTasks[0].TaskId);
        }
        planter.AddTask();
        int task = planter.AvailableManufacturingTasks[0].TaskId;
        planter.SetRecipe(task, recipe);
        planter.SetMode(task, ManufacturingMode.Forever);
        planter.SetActive(task, true);
        Say("job: " + Describe(planter));
    }

    [TerminalAction("botanyseed", "put one of an item straight into the powered planter's input: botanyseed <item>")]
    private static void Seed(string item)
    {
        if (Planter is not { } planter)
        {
            Say("seed: no planter");
            return;
        }
        Item seed = ThingCreator.Create(Vessel, planter.LocalGridCoord, Find<ItemDef>(item));
        seed.Quantity = 1;
        Say($"seed: {planter.SetInStorage(seed)} " + Describe(planter));
    }

    [TerminalAction("botanyprogress", "print how many game seconds the powered planter's growth has come")]
    private static void Progress() =>
        Say("progress: " + (Planter is { } planter ? planter.CurrentProgress.ToString("0", System.Globalization.CultureInfo.InvariantCulture) : "no planter"));

    [TerminalAction("botanyripen", "skip the growth under way to half a game second before its harvest")]
    private static void Ripen()
    {
        if (Planter is not { IsMaking: true } planter)
        {
            Say("ripen: refused, nothing is growing");
            return;
        }
        planter.CurrentProgress = planter.ProcessTime - 0.5f;
        Say("ripen: " + Describe(planter));
    }

    [TerminalAction("botanygrow", "set the growth under way to a percentage of its time: botanygrow <percent>")]
    private static void Grow(int percent)
    {
        if (Planter is not { IsMaking: true } planter)
        {
            Say("grow: refused, nothing is growing");
            return;
        }
        planter.CurrentProgress = planter.ProcessTime * percent / 100f;
        Say("grow: " + Describe(planter));
    }

    [TerminalAction("botanyswitch", "switch the powered planter on or off: botanyswitch <true|false>")]
    private static void Switch(bool on)
    {
        if (Planter is not { } planter)
        {
            Say("switch: no planter");
            return;
        }
        planter.IsOn = on;
        Say("switch: " + Describe(planter));
    }

    [TerminalAction("botanystate", "print the powered planter's state")]
    private static void State() => Say("state: " + (Planter is { } planter ? Describe(planter) : "no planter"));

    internal static string Describe(Planter planter) =>
        $"planter id={planter.ReferenceId} cell={planter.LocalGridCoord.X},{planter.LocalGridCoord.Y} powered={planter.IsOnAndPowered} job={planter.CurrentManufacturingTask?.PrefabName ?? "none"} growing={planter.IsMaking} input={Stack(planter.FirstInput())} output={Stack(planter.Output)} layers={Layers(planter)}{Water(planter)}";

    // How high the tank's deep water stands, from 0.13 (drained) to 1 (full).
    private static string Water(Planter planter)
    {
        int water = planter.ThingDef.HandleIndexOf("Water");
        return water < 0 ? "" : FormattableString.Invariant($" water={planter.Sprites![water].CachedTransform.LocalScale.Y:0.00}");
    }

    // The crop layers on show, each with its height and tilt as drawn, such as "Plants.Rice*0.72/1.1".
    private static string Layers(Planter planter)
    {
        List<string> shown = [];
        for (int i = 0; planter.Sprites is { } sprites && planter.ThingDef.HandleNames is { } names && i < sprites.Length; i++)
        {
            if (sprites[i].Enabled && names[i] is { } name && name.Contains('.'))
            {
                Transform drawn = sprites[i].CachedTransform;
                shown.Add(FormattableString.Invariant($"{name}*{drawn.LocalScale.Y:0.00}/{drawn.LocalRotation:0.0}"));
            }
        }
        return shown.Count == 0 ? "none" : string.Join(",", shown);
    }

    private static string Stack(Item? item) => item is null ? "none" : $"{item.Quantity}x{item.ThingDef.Id}";

    private static T Find<T>(string id) where T : ThingDef => (T)GameBoot.Defs.Find<ThingDef>(id);
}
#endif
