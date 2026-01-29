using UnityEngine;

public interface IGridLayout
{
    Vector3 GetCellPosition(int row, int col, Vector3 cellScale, Rect bounds, float xOffset);
    Vector3 GetCellScale(LevelData data, Rect bounds, Vector3 prefabScale);
}