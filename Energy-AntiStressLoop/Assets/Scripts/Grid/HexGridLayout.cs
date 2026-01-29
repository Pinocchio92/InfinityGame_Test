using UnityEngine;

public class HexGridLayout : IGridLayout
{
    public Vector3 GetCellScale(LevelData data, Rect bounds, Vector3 prefabScale)
    {
        Vector3 scale = prefabScale;

        float gridWidth;
        float gridHeight;

        while (true)
        {
            // TRUE pointy-top hex grid size
            gridWidth = scale.x * (0.75f * (data.Columns - 1) + 1f);
            gridHeight = scale.y * data.Rows;

            if (gridWidth <= bounds.size.x &&
                gridHeight <= bounds.size.y)
                break;

            scale *= 0.95f;
        }

        return scale;
    }

    public Vector3 GetCellPosition(int row, int col, Vector3 cellScale, Rect bounds, float xOffset)
    {
        float hexWidth = cellScale.x;
        float hexHeight = cellScale.y;

        float x = col * (hexWidth * 0.75f);
        float y = -row * hexHeight;

        // Offset odd columns vertically
        if ((col & 1) == 1)
        {
            y -= hexHeight * 0.5f;
        }

        // Match original square grid behavior (center X only)
        x -= bounds.size.x * 0.5f;
        x += hexWidth * 0.5f;
        x += xOffset;

        y += hexHeight * 0.5f;

        return new Vector3(x, y, 0);
    }

}