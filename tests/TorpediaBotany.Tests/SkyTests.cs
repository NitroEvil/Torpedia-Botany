namespace TorpediaBotany.Tests;

public sealed class SkyTests
{
    [Test]
    public async Task IsOpen_when_no_cell_above_is_blocked()
    {
        await Assert.That(Sky.IsOpen(2, 6, _ => false)).IsTrue();
    }

    [Test]
    public async Task IsOpen_is_false_when_a_cell_above_is_blocked()
    {
        await Assert.That(Sky.IsOpen(2, 6, row => row == 5)).IsFalse();
    }

    [Test]
    public async Task IsOpen_is_false_when_the_planter_cell_is_blocked()
    {
        await Assert.That(Sky.IsOpen(2, 6, row => row == 2)).IsFalse();
    }

    [Test]
    public async Task IsOpen_ignores_cells_below_the_planter()
    {
        await Assert.That(Sky.IsOpen(2, 6, row => row < 2)).IsTrue();
    }

    [Test]
    public async Task IsOpen_checks_up_to_the_top_row_only()
    {
        List<int> checkedRows = [];
        Sky.IsOpen(2, 6, row =>
        {
            checkedRows.Add(row);
            return false;
        });
        await Assert.That(checkedRows).IsEquivalentTo([2, 3, 4, 5], CollectionOrdering.Matching);
    }
}
