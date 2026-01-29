using System.Collections.Generic;
using UnityEngine;

public class SimpleCheckConnection : ICheckConnectionStrategy
{
    private static readonly Vector2Int[] Dir =
    {
        new Vector2Int(-1, 0), // top
        new Vector2Int(0, 1),  // right
        new Vector2Int(1, 0),  // bottom
        new Vector2Int(0, -1)  // left
    };

    private static readonly int[] Opposite = { 2, 3, 0, 1 };

    // --------------------------------------------
    // Local validation (optional query)
    // --------------------------------------------
    public bool Validate(bool[] connections, int r, int c, ConnectionChecker context)
    {
        bool[] cons = GetConnections(context, r, c);

        for (int side = 0; side < 4; side++)
        {
            if (!cons[side]) continue;

            int nr = r + Dir[side].x;
            int nc = c + Dir[side].y;

            if (!Inside(context, nr, nc)) continue;

            if (GetConnections(context, nr, nc)[Opposite[side]] &&
                context.grid[nr, nc].IsConnectedToSource)
            {
                return true;
            }
        }

        return false;
    }

    // --------------------------------------------
    // Full rebuild from all sources/highlighted nodes
    // --------------------------------------------
    public void RebuildConnections(ConnectionChecker context, List<Vector2Int> sources)
    {
        int rows = context.grid.GetLength(0);
        int cols = context.grid.GetLength(1);

        // 1️⃣ Clear all previous highlights
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                context.grid[r, c].IsConnectedToSource = false;

        // 2️⃣ Flood-fill from all sources/highlighted nodes
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();

        foreach (var source in sources)
        {
            queue.Enqueue(source);
            visited.Add(source);
            context.grid[source.x, source.y].IsConnectedToSource = true;
        }

        while (queue.Count > 0)
        {
            Vector2Int p = queue.Dequeue();
            int r = p.x;
            int c = p.y;

            bool[] cons = GetConnections(context, r, c);

            for (int side = 0; side < 4; side++)
            {
                if (!cons[side]) continue;

                int nr = r + Dir[side].x;
                int nc = c + Dir[side].y;
                Vector2Int neighborPos = new Vector2Int(nr, nc);

                if (!Inside(context, nr, nc)) continue;
                if (visited.Contains(neighborPos)) continue;

                bool[] nCons = GetConnections(context, nr, nc);

                if (nCons[Opposite[side]])
                {
                    context.grid[nr, nc].IsConnectedToSource = true;
                    queue.Enqueue(neighborPos);
                    visited.Add(neighborPos);
                }
            }
        }
    }

    // --------------------------------------------
    // Helpers
    // --------------------------------------------
    private bool[] GetConnections(ConnectionChecker context, int r, int c)
    {
        return NodeBase.GetRotatedConnections(
            context.grid[r, c].NodeData.Connections,
            context.grid[r, c].RotationIndex);
    }

    private bool Inside(ConnectionChecker context, int r, int c)
    {
        return r >= 0 && c >= 0 &&
               r < context.grid.GetLength(0) &&
               c < context.grid.GetLength(1);
    }
}