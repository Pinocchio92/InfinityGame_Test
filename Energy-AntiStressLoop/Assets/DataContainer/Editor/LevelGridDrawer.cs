using System.Runtime.ExceptionServices;
using UnityEditor;
using UnityEngine;

public static class LevelGridDrawer
{
    public static int SelectedIndex = -1;

    public static void DrawGrid(LevelData data, float cellSize = 40f)
    {
        if (data.GridType == GridType.Hexagon)
            DrawHexGrid(data, cellSize);
        else
            DrawSquareGrid(data, cellSize);
    }

    private static void HandleCellInput(Rect rect, int index, Event e)
    {
        if (e.type == EventType.MouseDown &&
            e.button == 0 &&
            rect.Contains(e.mousePosition))
        {
            // Toggle selection
            if (SelectedIndex == index)
                SelectedIndex = -1; // Deselect
            else
                SelectedIndex = index; // Select

            e.Use();
            GUI.changed = true;
        }
    }

    private static void DrawCell(
    Rect rect,
    GridItem node,
    int index,
    int row,
    int col)
    {
        bool isSelected = index == SelectedIndex;

        // Background
        Color bg = node != null ? Color.gray : Color.gray * 1.2f;
        if (isSelected) bg = new Color(0.3f, 0.6f, 1f, 0.8f);
        EditorGUI.DrawRect(rect, bg);

        // Border
        Handles.color = isSelected ? Color.cyan : Color.black;
        Handles.DrawLine(rect.min, new Vector3(rect.xMax, rect.y));
        Handles.DrawLine(new Vector3(rect.xMax, rect.y), rect.max);
        Handles.DrawLine(rect.max, new Vector3(rect.x, rect.yMax));
        Handles.DrawLine(new Vector3(rect.x, rect.yMax), rect.min);

        // Label
        GUI.Label(rect, $"{row},{col}", EditorStyles.centeredGreyMiniLabel);

        // Draw solid connections if node exists
        if (node != null && node.Node.Connections != null && node.Node.Connections.Length == 4)
        {
            Vector2 center = new Vector2(rect.x + rect.width / 2, rect.y + rect.height / 2);
            float halfW = rect.width / 2;
            float halfH = rect.height / 2;

            Handles.color = Color.white; // connection line color

            float lineThickness = 6f; // solid thick line

            // Draw each line individually
            if (node.Node.Connections[0]) // Top
                Handles.DrawAAPolyLine(lineThickness, center, new Vector2(center.x, center.y - halfH));
            if (node.Node.Connections[1]) // Right
                Handles.DrawAAPolyLine(lineThickness, center, new Vector2(center.x + halfW, center.y));
            if (node.Node.Connections[2]) // Bottom
                Handles.DrawAAPolyLine(lineThickness, center, new Vector2(center.x, center.y + halfH));
            if (node.Node.Connections[3]) // Left
                Handles.DrawAAPolyLine(lineThickness, center, new Vector2(center.x - halfW, center.y));
        }
    }
    private static Vector3[] GetConnectionLine(
    Vector2 center,
    float halfW,
    float halfH,
    bool[] connections,
    int topIndex, int leftIndex, int rightIndex, int bottomIndex)
    {
        // Build a list of lines
        System.Collections.Generic.List<Vector3> lines = new System.Collections.Generic.List<Vector3>();

        // Top
        if (connections[0])
            lines.AddRange(new Vector3[] { center, new Vector3(center.x, center.y - halfH) });

        // Right
        if (connections[1])
            lines.AddRange(new Vector3[] { center, new Vector3(center.x + halfW, center.y) });

        // Bottom
        if (connections[2])
            lines.AddRange(new Vector3[] { center, new Vector3(center.x, center.y + halfH) });

        // Left
        if (connections[3])
            lines.AddRange(new Vector3[] { center, new Vector3(center.x - halfW, center.y) });

        return lines.ToArray();
    }

    private static bool[] GetRotatedConnections( bool[] connections, int rotationIndex, GridType gridType)
    {
        int count = GridDirectionUtility.GetDirectionCount(gridType);

        if (connections == null || connections.Length != count)
            return new bool[count];

        bool[] rotated = new bool[count];

        // Rotate clockwise by rotationIndex steps
        for (int i = 0; i < count; i++)
        {
            rotated[(i + rotationIndex) % count] = connections[i];
        }

        return rotated;
    }

    private static void DrawSquareGrid(LevelData data, float cellSize)
    {
        Rect gridRect = GUILayoutUtility.GetRect(
            data.Columns * cellSize,
            data.Rows * cellSize
        );

        Event e = Event.current;

        for (int r = 0; r < data.Rows; r++)
        {
            for (int c = 0; c < data.Columns; c++)
            {
                int index = r * data.Columns + c;

                Rect cellRect = new Rect(
                    gridRect.x + c * cellSize,
                    gridRect.y + r * cellSize,
                    cellSize,
                    cellSize
                );

                HandleCellInput(cellRect, index, e);
                DrawSquareCell(cellRect, data.NodeData[index], index, data);
            }
        }
    }

    private static void DrawHexGrid(LevelData data, float cellSize)
    {
        float radius = cellSize * 0.5f;

        float hexWidth = Mathf.Sqrt(3f) * radius;
        float hexHeight = 2f * radius;

        float colSpacing = hexWidth * 0.85f;
        float rowSpacing = hexHeight * 0.75f;

        float gridWidth = data.Columns * colSpacing + hexWidth * 0.5f;
        float gridHeight = data.Rows * rowSpacing + hexHeight * 0.25f;

        Rect gridRect = GUILayoutUtility.GetRect(gridWidth, gridHeight);
        Event e = Event.current;

        for (int r = 0; r < data.Rows; r++)
        {
            float xOffset = (r % 2 == 1) ? colSpacing * 0.5f : 0f;

            for (int c = 0; c < data.Columns; c++)
            {
                int index = r * data.Columns + c;

                Vector2 center = new Vector2(
                    gridRect.x + c * colSpacing + xOffset + hexWidth * 0.5f,
                    gridRect.y + r * rowSpacing + hexHeight * 0.5f
                );

                Rect cellRect = new Rect(
                    center.x - hexWidth * 0.5f,
                    center.y - hexHeight * 0.5f,
                    hexWidth,
                    hexHeight
                );

                HandleCellInput(cellRect, index, e);
                DrawHexCell(center, hexWidth, hexHeight, data.NodeData[index], index, data);
            }
        }
    }

    private static void DrawHexCell(Vector2 center, float width, float height, GridItem node, int index, LevelData data)
    {
        bool isSelected = index == SelectedIndex;

        Vector3[] points = new Vector3[6];
        for (int i = 0; i < 6; i++)
        {
            float angle = Mathf.Deg2Rad * (60 * i - 30);
            points[i] = center + new Vector2(
                Mathf.Cos(angle) * width * 0.5f,
                Mathf.Sin(angle) * height * 0.5f
            );
        }

        // Fill by node type
        if (node != null)
        {
            Handles.color = GetNodeTypeColor(node.Node.ItemShape);
            Handles.DrawAAConvexPolygon(points);
        }

        // Selection overlay
        if (isSelected)
        {
            Handles.color = new Color(0.2f, 0.6f, 1f, 0.4f);
            Handles.DrawAAConvexPolygon(points);
        }

        // Outline
        Handles.color = Color.black;
        Handles.DrawAAPolyLine(2f, points[0], points[1], points[2], points[3], points[4], points[5], points[0]);

        if (node == null) return;

        DrawConnectionsHex(center, width, height, node, data.GridType);
    }

    private static void DrawSquareCell( Rect rect, GridItem node, int index, LevelData data)
    {
        bool isSelected = index == SelectedIndex;

        if (node != null)
        {
            Color baseColor = GetNodeTypeColor(node.Node.ItemShape);
            EditorGUI.DrawRect(rect, baseColor);
        }

        // Selection overlay
        if (isSelected)
        {
            EditorGUI.DrawRect(
                rect,
                new Color(0.2f, 0.6f, 1f, 0.35f)
            );
        }

        // Border
        Handles.color = Color.black;
        Handles.DrawAAPolyLine(
            2f,
            new Vector3(rect.xMin, rect.yMin),
            new Vector3(rect.xMax, rect.yMin),
            new Vector3(rect.xMax, rect.yMax),
            new Vector3(rect.xMin, rect.yMax),
            new Vector3(rect.xMin, rect.yMin)
        );

        if (node == null) return;

        DrawSquareConnections(rect, node, data.GridType);
    }

    private static void DrawConnectionsHex(Vector2 center, float width, float height, GridItem node, GridType gridType)
    {
        Vector2[] directions =
            GridDirectionUtility.GetDirectionVectors(gridType);

        bool[] rotated =
            GetRotatedConnections(node.Node.Connections, node.RotationIndex, gridType);

        float radius = width * 0.45f;
        float thickness = Mathf.Clamp(width / 10f, 3f, 8f);

        Handles.color = Color.white;

        for (int i = 0; i < directions.Length; i++)
        {
            if (!rotated[i]) continue;

            Vector2 end = center + directions[i].normalized * radius;
            Handles.DrawAAPolyLine(thickness, center, end);
        }
    }

    private static void DrawSquareConnections(Rect rect, GridItem node, GridType gridType)
    {
        int directionCount =
            GridDirectionUtility.GetDirectionCount(gridType);

        Vector2[] directions =
            GridDirectionUtility.GetDirectionVectors(gridType);

        bool[] rotated =
            GetRotatedConnections(node.Node.Connections, node.RotationIndex, gridType);

        Vector2 center = rect.center;
        float radius = rect.width * 0.45f;
        float thickness = Mathf.Clamp(rect.width / 10f, 3f, 8f);

        Handles.color = Color.white;

        for (int i = 0; i < directionCount; i++)
        {
            if (!rotated[i]) continue;

            Vector2 end = center + directions[i] * radius;
            Handles.DrawAAPolyLine(thickness, center, end);
        }
    }

    private static Color GetNodeTypeColor(NodeType type)
    {
        switch (type)
        {
            case NodeType.Source:
                return new Color(0.3f, 0.8f, 0.3f, 0.35f); // green, same as before

            case NodeType.Consumer:
                return new Color(0.9f, 0.3f, 0.3f, 0.35f); // reddish

            case NodeType.Connection:
            default:
                return new Color(0.95f, 0.9f, 0.3f, 0.35f); // yellowish
        }
    }
}