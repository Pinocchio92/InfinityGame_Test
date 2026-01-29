using UnityEngine;

public static class GridDirectionUtility
{
    // How many sides / directions does this grid have?
    public static int GetDirectionCount(GridType type)
    {
        switch (type)
        {
            case GridType.Hexagon:
                return 6;

            case GridType.Square:
            default:
                return 4;
        }
    }

    // Direction vectors (clockwise)
    public static Vector2[] GetDirectionVectors(GridType type)
    {
        switch (type)
        {
            case GridType.Hexagon:
                return new Vector2[]
                {
                    new Vector2( 0.5f, -1f), // Top-Right
                    new Vector2( 1f,  0f),   // Right
                    new Vector2( 0.5f,  1f), // Bottom-Right
                    new Vector2(-0.5f,  1f), // Bottom-Left
                    new Vector2(-1f,  0f),   // Left
                    new Vector2(-0.5f, -1f)  // Top-Left
                };

            case GridType.Square:
            default:
                return new Vector2[]
                {
                    -Vector2.up,    // Top
                    Vector2.right, // Right
                    -Vector2.down,  // Bottom
                    Vector2.left   // Left
                };
        }
    }
}