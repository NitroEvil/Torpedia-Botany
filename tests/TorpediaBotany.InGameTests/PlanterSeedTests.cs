namespace TorpediaBotany.InGameTests;

[RequiresGame]
[NotInParallel]
[ClassDataSource<GameSession>(Shared = SharedType.PerTestSession)]
public sealed class PlanterSeedTests(GameSession game)
{
    // Long enough for a planter that stops and restarts every other tick to raise about 25 warnings.
    private const int _watchMs = 5000;

    [Test]
    public async Task A_potato_harvest_reseeds_the_planter_and_raises_no_warning()
    {
        await TwoPotatoHarvests(pauseMs: 0);
    }

    /// <summary>
    /// Played slowly for someone watching. Ends when they close the game's window.
    /// </summary>
    [Test]
    [Explicit]
    public async Task Watch_a_potato_harvest_reseed_the_planter()
    {
        await TwoPotatoHarvests(pauseMs: 20000);
        await game.Closed;
    }

    [Test]
    public async Task An_orange_harvest_stays_in_the_output_and_the_planter_asks_once_for_its_next_seed()
    {
        await Start("Oranges", "Botany.OrangeSeeds", pauseMs: 0);
        int planted = game.Mark();

        await game.Ask("botanyripen", "trace: harvest");
        await game.WaitForPlanter("job=none growing=False input=none output=3xOranges");

        await Task.Delay(_watchMs);
        await game.WaitForPlanter("job=none growing=False input=none output=3xOranges");
        await Assert.That(game.Count("trace: bench stopped making Oranges missing=Botany.OrangeSeeds", planted)).IsEqualTo(1);
        await Assert.That(game.Count("trace: bench stopped", planted)).IsEqualTo(1);
    }

    [Test]
    public async Task A_crop_planted_after_its_job_is_removed_mid_growth_starts_from_nothing()
    {
        await Start("Potatoes", "Potatoes", pauseMs: 0);
        await game.Ask("timescale 8", "timescale");
        await Task.Delay(_watchMs);
        await game.Ask("timescale 1", "timescale");
        await Assert.That(await Progress()).IsGreaterThan(20);

        await game.Ask("botanyjob Oranges", "job: planter");
        await game.Ask("botanyseed Botany.OrangeSeeds", "seed:");
        await game.WaitForPlanter("job=Oranges growing=True");
        await Assert.That(await Progress()).IsLessThan(10);
    }

    private async Task<int> Progress() => int.Parse((await game.Ask("botanyprogress", @"progress: (\d+)")).Groups[1].Value);

    [Test]
    public async Task A_potato_shows_one_stage_at_a_time_and_moves_through_them_as_it_grows()
    {
        await Start("Potatoes", "Potatoes", pauseMs: 0);
        await game.WaitForPlanter(@"layers=Stage1\.Potatoes(?!\S*,)");
        await game.Ask("botanygrow 50", "grow: planter");
        await game.WaitForPlanter(@"layers=Stage4\.Potatoes(?!\S*,)");
        await game.Ask("botanygrow 95", "grow: planter");
        await game.WaitForPlanter(@"layers=Stage6\.Potatoes(?!\S*,)");
    }

    [Test]
    public async Task A_growing_potato_gets_taller_within_a_stage_and_sways()
    {
        await Start("Potatoes", "Potatoes", pauseMs: 0);
        await game.Ask("botanygrow 10", "grow: planter");
        await game.WaitForPlanter(@"layers=Stage1\.Potatoes\*0\.[6-9]\d/");
        await game.WaitForPlanter(@"Potatoes\*\S+/-0\.0");
    }

    /// <summary>
    /// Played for someone watching: potatoes grow to harvest, then an orange tree. Ends when they close the game's window.
    /// </summary>
    [Test]
    [Explicit]
    public async Task Watch_potatoes_and_an_orange_tree_grow()
    {
        await Start("Potatoes", "Potatoes", pauseMs: 0);
        await game.Ask("camzoom 0", "camzoom set");
        await game.WaitFor("trace: harvest", game.Mark(), 180);
        await game.Ask("botanyjob Oranges", "job: planter");
        await game.Ask("botanyseed Botany.OrangeSeeds", "seed: True");
        await game.Closed;
    }

    private async Task TwoPotatoHarvests(int pauseMs)
    {
        await Start("Potatoes", "Potatoes", pauseMs);
        int planted = game.Mark();

        await Task.Delay(pauseMs);
        await game.Ask("botanyripen", "trace: harvest");
        await game.WaitForPlanter("job=Potatoes growing=True input=1xPotatoes output=3xPotatoes");
        await Task.Delay(pauseMs);
        await game.Ask("botanyripen", "trace: harvest");
        await game.WaitForPlanter("job=Potatoes growing=True input=1xPotatoes output=6xPotatoes");

        await Task.Delay(_watchMs);
        await Assert.That(game.Count("trace: bench stopped", planted)).IsEqualTo(0);
    }

    private async Task Start(string crop, string seed, int pauseMs)
    {
        await game.Load(GameSession.World);
        string planter = (await game.Ask("botanystate", @"state: planter id=(\d+)")).Groups[1].Value;
        await game.Ask($"find {planter}", "found");
        await game.WaitForPlanter("powered=True");
        await Task.Delay(pauseMs);
        await game.Ask($"botanyjob {crop}", "job: planter");
        await game.Ask($"botanyseed {seed}", "seed: True");
        await game.WaitForPlanter($"job={crop} growing=True");
    }
}
