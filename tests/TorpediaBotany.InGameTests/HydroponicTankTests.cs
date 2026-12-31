using System.Text.RegularExpressions;

namespace TorpediaBotany.InGameTests;

[RequiresGame]
[NotInParallel]
[ClassDataSource<GameSession>(Shared = SharedType.PerTestSession)]
public sealed class HydroponicTankTests(GameSession game)
{
    private const int _watchMs = 5000;

    [Test]
    public async Task A_seaweed_harvest_reseeds_the_tank_and_raises_no_warning()
    {
        await Start("Seaweed", "Seaweed");
        int planted = game.Mark();

        await game.Ask("botanyripen", "trace: harvest");
        await game.WaitForPlanter("job=Seaweed growing=True input=1xSeaweed output=2xSeaweed");

        await Task.Delay(_watchMs);
        await Assert.That(game.Count("trace: bench stopped", planted)).IsEqualTo(0);
    }

    [Test]
    public async Task A_rice_harvest_stays_in_the_output_and_the_tank_asks_once_for_its_next_seed()
    {
        await Start("Rice", "Botany.RiceSeeds");
        int planted = game.Mark();

        await game.Ask("botanyripen", "trace: harvest");
        await game.WaitForPlanter("job=none growing=False input=none output=6xRice layers=none");

        await Task.Delay(_watchMs);
        await Assert.That(game.Count("trace: bench stopped making Rice missing=Botany.RiceSeeds", planted)).IsEqualTo(1);
        await Assert.That(game.Count("trace: bench stopped", planted)).IsEqualTo(1);
    }

    [Test]
    [Arguments("Potatoes")]
    [Arguments("Oranges")]
    public async Task The_tank_does_not_offer_a_planter_crop(string crop)
    {
        await Place();
        await game.Ask($"botanyjob {crop}", "job: refused");
    }

    [Test]
    [Arguments("Rice")]
    [Arguments("Seaweed")]
    public async Task A_planter_does_not_offer_a_tank_crop(string crop)
    {
        await game.Load(GameSession.World);
        await game.Ask($"botanyjob {crop}", "job: refused");
    }

    [Test]
    public async Task Seaweed_grows_taller_and_sways_until_the_tank_is_switched_off()
    {
        await Start("Seaweed", "Seaweed");

        await game.Ask("botanygrow 25", "grow: planter");
        await game.WaitForPlanter(@"layers=Stage2\.Seaweed\*0\.[5-9]\d/");
        await game.Ask("botanygrow 75", "grow: planter");
        await game.WaitForPlanter(@"layers=Stage5\.Seaweed\*0\.[89]\d/");
        await Assert.That(await TiltsOverTwoSeconds()).IsGreaterThan(1);

        await game.Ask("botanyswitch false", "switch: planter");
        await game.WaitForPlanter("growing=False");
        await Assert.That(await TiltsOverTwoSeconds()).IsEqualTo(1);
    }

    [Test]
    public async Task The_tank_fills_for_seaweed_and_drains_when_its_crop_changes()
    {
        await Start("Seaweed", "Seaweed");
        await game.WaitForPlanter(@"water=0\.[2-9]");
        await game.WaitForPlanter(@"water=1\.00");

        await game.Ask("botanyjob Rice", "job: planter");
        await game.WaitForPlanter(@"water=0\.[2-9]");
        await game.WaitForPlanter(@"water=0\.13");
    }

    private async Task<int> TiltsOverTwoSeconds()
    {
        HashSet<string> tilts = [];
        for (int i = 0; i < 5; i++)
        {
            Match state = await game.Ask("botanystate", @"state: planter .*Stage\d\.Seaweed\*[\d.]+/(-?[\d.]+)");
            tilts.Add(state.Groups[1].Value);
            await Task.Delay(400);
        }
        return tilts.Count;
    }

    private async Task Place()
    {
        await game.Load(GameSession.World);
        // The world's planter stands in the one place aboard that takes a device two tiles high, so the tank takes its place.
        string planter = (await game.Ask("botanystate", @"state: planter id=(\d+)")).Groups[1].Value;
        await game.Ask($"delete {planter}", "deleted '");
        await game.Ask("botanyplace Botany.HydroponicTank", "place: built");
        await game.WaitForPlanter("powered=True");
    }

    private async Task Start(string crop, string seed)
    {
        await Place();
        await game.Ask($"botanyjob {crop}", "job: planter");
        await game.Ask($"botanyseed {seed}", "seed: True");
        await game.WaitForPlanter($"job={crop} growing=True");
    }
}
