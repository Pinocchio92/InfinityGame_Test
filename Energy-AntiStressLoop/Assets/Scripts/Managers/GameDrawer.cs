using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GameDrawer : MonoBehaviour
{
    private LevelData currentLevelData;
    private INodeFactory nodeFactory;
    private IGridLayout gridLayout;
    IConnectionChecker connectionChecker;


    #region MonoBehaviour
    private void OnEnable()
    {
        GameManager.Instance.OnLevelDataLoaded += Instance_OnLevelDataLoaded;
        GameManager.Instance.OnGameStateChanged += Instance_OnGameStateChanged;
    }
    private void OnDisable()
    {
        GameManager.Instance.OnLevelDataLoaded -= Instance_OnLevelDataLoaded;
        GameManager.Instance.OnGameStateChanged -= Instance_OnGameStateChanged;
    }
    #endregion

    #region local methods
    private void GenerateGrid()
    {
        Rect bounds = CalculateBounds();

        Vector3 scale =
            gridLayout.GetCellScale(currentLevelData, bounds, currentLevelData.Prefab.transform.localScale);

        NodeBase[,] grid = new NodeBase[currentLevelData.Rows, currentLevelData.Columns];
        connectionChecker = new ConnectionChecker(grid);
        for (int i = 0; i < currentLevelData.Rows; i++)
        {
            for (int j = 0; j < currentLevelData.Columns; j++)
            {
                GridItem item = currentLevelData.NodeData[i * currentLevelData.Columns + j];
                NodeBase node = nodeFactory.CreateFromPreset(item);
                grid[i,j] = node;
                node.InitializeCell( connectionChecker, i, j, currentLevelData.NodeData[i * currentLevelData.Columns + j].Node, currentLevelData.NodeData[i * currentLevelData.Columns + j].RotationIndex);
                float XOffset = CalculateXOffset(bounds, scale);
                node.transform.SetParent(transform);
                node.transform.localScale = scale;
                node.transform.localPosition =
                    gridLayout.GetCellPosition(i, j, scale, bounds, XOffset) + new Vector3(0,2,0);
                node.gameObject.SetActive(true);
            }
        }

        connectionChecker.RebuildConnections(0, 0);
        
    }
    void ReleaseGrid()
    {
        int count = transform.childCount;
        GameObject[] children = new GameObject[count];

        for (int i = 0; i < count; i++)
        {
            children[i] = transform.GetChild(i).gameObject;
        }

        for (int i = 0; i < count; i++)
        {
            Destroy(children[i]);
        }
    }

    private Vector3 CalculateCellScale( Rect boundry)
    {
        
        var cellRect = currentLevelData.Prefab.transform.localScale;
        while (cellRect.x * currentLevelData.Columns > boundry.size.x || cellRect.y * currentLevelData.Rows> boundry.size.y )
        {
            cellRect *= .95f;
        }
        return cellRect;
    }
    private float CalculateXOffset(Rect _boundry , Vector3 cellScale)
    {
       return Mathf.Abs((currentLevelData.Columns * cellScale.x) - (_boundry.size.x)) / 2;

    }
    private Rect CalculateBounds()
    {
        Rect gridBoundry = new Rect();
        gridBoundry.center = Vector3.zero;
        gridBoundry.size = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width - 30, Screen.height - 30)) * 2;
        return gridBoundry;
    }
    #endregion

    #region ActionCallbacks
    private void Instance_OnLevelDataLoaded(LevelData obj)
    {
        currentLevelData = obj;
        nodeFactory = currentLevelData.GridType == GridType.Hexagon
            ? new HexaNodeFactory(obj.Prefab)
            : new SquareNodeFactory(obj.Prefab);

        gridLayout = GridLayoutFactory.Create(currentLevelData.GridType);

        GenerateGrid();
        AmplitudeManager.Instance.LogEvent("Level Starting " + obj.LevelID);
    }
    private void Instance_OnGameStateChanged(GameState state)
    {
        if (state == GameState.LevelCompleted || state == GameState.LevelStopped)
            ReleaseGrid(); 
    }

    #endregion
}
