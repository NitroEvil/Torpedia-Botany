namespace TorpediaBotany.InGameTests;

/// <summary>
/// Makes the "Botany Planter" world the other tests load: the Rag Tag Crew starter ship, fuelled, with a switched-on
/// powered planter on its own power cable, no job queued and no potato or orange seed aboard.
/// </summary>
[RequiresGame]
[NotInParallel]
[ClassDataSource<GameSession>(Shared = SharedType.PerTestSession)]
public sealed class TestWorld(GameSession game)
{
    /// <summary>
    /// Run it alone: it needs the game at its main menu.
    /// </summary>
    [Test]
    [Explicit]
    public async Task Make_the_Botany_Planter_world()
    {
        await game.Ask("new RagTagCrew", "arrived at", 60);
        await game.Ask("fillall", "generators full");
        await game.Ask("botanyplace Botany.Planter", "place: built");
        await game.WaitForPlanter("powered=True");
        await game.Ask($"save {GameSession.World}", $"saved game '{GameSession.World.ToLowerInvariant()}'");
    }
}
