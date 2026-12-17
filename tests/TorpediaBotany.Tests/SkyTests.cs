namespace TorpediaBotany.Tests;

public sealed class SkyTests
{
    [Fact]
    public void IsOpen_when_no_cell_above_is_blocked() => Assert.True(Sky.IsOpen(2, 6, _ => false));

    [Fact]
    public void IsOpen_is_false_when_a_cell_above_is_blocked() => Assert.False(Sky.IsOpen(2, 6, row => row == 5));

    [Fact]
    public void IsOpen_is_false_when_the_planter_cell_is_blocked() => Assert.False(Sky.IsOpen(2, 6, row => row == 2));

    [Fact]
    public void IsOpen_ignores_cells_below_the_planter() => Assert.True(Sky.IsOpen(2, 6, row => row < 2));

    [Fact]
    public void IsOpen_checks_up_to_the_top_row_only()
    {
        List<int> checkedRows = [];
        Sky.IsOpen(2, 6, row =>
        {
            checkedRows.Add(row);
            return false;
        });
        Assert.Equal([2, 3, 4, 5], checkedRows);
    }
}
