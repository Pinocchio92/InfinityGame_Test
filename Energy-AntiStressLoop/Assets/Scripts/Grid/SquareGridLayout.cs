using UnityEngine;

public class SquareGridLayout : IGridLayout
{
    public Vector3 GetCellScale(LevelData data, Rect bounds, Vector3 prefabScale)
    {
        Vector3 scale = prefabScale;

        while (scale.x * data.Columns > bounds.size.x ||
               scale.y * data.Rows > bounds.size.y)
        {
            scale *= 0.95f;
        }

        return scale;
    }

    public Vector3 GetCellPosition(int row, int col, Vector3 cellScale, Rect bounds, float xOffset)
    {
        //// Total width and height of the grid based on number of cells that fit in bounds
        //float totalWidth = cellScale.x * Mathf.Floor(bounds.width / cellScale.x);
        //float totalHeight = cellScale.y * Mathf.Floor(bounds.height / cellScale.y);

        //float x = (col * cellScale.x) - totalWidth / 2 + cellScale.x / 2;
        //float y = -row * cellScale.y + totalHeight / 2 - cellScale.y / 2;

        return new Vector3((col * cellScale.x) - (bounds.size.x / 2) + (cellScale.x / 2) + xOffset, (-row * cellScale.y) + cellScale.y / 2, 0);

        //return new Vector3(x, y, 0);
    }



}