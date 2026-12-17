namespace TorpediaBotany;

internal static class Sky
{
    /// <summary>
    /// True when no cell of a grid column is blocked from row <paramref name="y"/> up to the top of the grid,
    /// <paramref name="height"/> rows tall.
    /// </summary>
    public static bool IsOpen(int y, int height, Func<int, bool> blocked)
    {
        for (int row = y; row < height; row++)
        {
            if (blocked(row))
            {
                return false;
            }
        }
        return true;
    }
}
