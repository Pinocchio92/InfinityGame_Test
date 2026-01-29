public static class GridLayoutFactory
{
    public static IGridLayout Create(GridType type)
    {
        return type == GridType.Hexagon
            ? new HexGridLayout()
            : new SquareGridLayout();
    }
}