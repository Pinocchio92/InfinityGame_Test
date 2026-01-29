using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Grid/Grid Item Palette")]
public class GridItemPalette : ScriptableObject
{
    public GridType GridType;
    public List<GridItemPreset> Items;
}

[System.Flags]
public enum ConnectionMask
{
    None = 0,

    // Square
    Up = 1 << 0,
    Right = 1 << 1,
    Down = 1 << 2,
    Left = 1 << 3,

    // Hex extras
    UpRight = 1 << 4,
    DownRight = 1 << 5
}