using System.Collections.Generic;
using UnityEngine;

public class ConnectionChecker : IConnectionChecker
{
    public NodeBase[,] grid;
    private readonly Dictionary<NodeType, ICheckConnectionStrategy> strategies;
    public bool ValidateNodeConnections(NodeData _node, int _row, int _col)
    {
        if (!strategies.TryGetValue(_node.ItemShape, out var strategy))
            return false;

        return strategy.Validate(_node.Connections,_row,_col, this);
        
    }
    public void RebuildConnections(int row, int col)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        // 1️⃣ Clear all previous connectivity
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                grid[r, c].IsConnectedToSource = false;

        // 2️⃣ Collect all true sources
        List<Vector2Int> sources = new List<Vector2Int>();
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r, c].NodeData.ItemShape == NodeType.Source)
                    sources.Add(new Vector2Int(r, c));
            }
        }

        // 3️⃣ Propagate connectivity from sources
        foreach (var source in sources)
        {
            if (strategies[grid[source.x, source.y].NodeData.ItemShape] is SimpleCheckConnection simple)
            {
                simple.RebuildConnections(this, new List<Vector2Int> { source });
            }
        }

        // 4️⃣ Update visuals
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                NodeBase node = grid[r, c];
                node.UpdateHighlight(); // updates based on IsConnectedToSource
            }
        }
    }

    public void ValidateAllCircuits()
    {
        int width = grid.GetLength(0);
        int height = grid.GetLength(1);
        bool allConnected =true;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                NodeBase node = grid[x, y];

                if (node == null)
                    continue;

                // Your logic here
                // e.g. check type, update, etc.
                if (node.NodeData.ItemShape == NodeType.Consumer)
                {
                    if (!node.IsConnectedToSource)
                    {
                        allConnected = false;
                    }
                }
                
            }
        }
        if (allConnected)
        {
            GameManager.Instance.SetGameState(GameState.LevelCompleted);
            SoundManager.Instance.PlaySound(SoundType.LevelComplete);
        }
            
    }

    public ConnectionChecker(NodeBase[,] grid)
    {
        this.grid = grid;

        strategies = new Dictionary<NodeType, ICheckConnectionStrategy>
        {
            { NodeType.Source, new SimpleCheckConnection() },
            { NodeType.Connection, new SimpleCheckConnection() },
            { NodeType.Consumer, new SimpleCheckConnection() }
        };
    }
}
