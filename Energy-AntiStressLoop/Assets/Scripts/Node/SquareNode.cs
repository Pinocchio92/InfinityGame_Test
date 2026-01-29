using UnityEngine;

public class SquareNode : NodeBase
{
    float duration = 0.2f;


    [SerializeField]
    Color HighlightedColor;
    [SerializeField]
    Color UnusedColor;
    [SerializeField]
    Color UtilizedColor;
    [SerializeField]
    Sprite sprite;
    [SerializeField]
    Material lineMaterial;

    public override void InitializeCell(IConnectionChecker _connectionChecker,int _row = -1, int _col = -1, NodeData _data = null, int _rotationIndex = 0)
    {
        connectionChecker = _connectionChecker;
        nodeData = _data;
        rotationindex = _rotationIndex;
        row = _row;
        coloumn = _col;
        sides = 4;

        if (renderer)
            renderer.sprite= nodeData.Sprite;

        if (nodeData.ItemShape == NodeType.Source)
            IsConnectedToSource = true;

       SetInitialRotation(nodeData.ItemShape != NodeType.Source && GameManager.Instance.DoRandomRotationOnStart);

        if (GameManager.Instance.DebugMode)
            AddConnectionImages(.45f);
    }

    private void AddConnectionImages(float radius = 50f)
    {
        if (nodeData.ItemShape == NodeType.None)
            return;

        if (sides == 0 || nodeData.Connections == null) return;

        float angleStep = 360f / sides;

        for (int i = 0; i < sides; i++)
        {
            // Start from TOP and rotate clockwise
            float angle = 90f - (angleStep * i);
            float rad = angle * Mathf.Deg2Rad;

            Vector2 position = new Vector2(
                Mathf.Cos(rad),
                Mathf.Sin(rad)
            ) * radius;

            // ---- Connection Icon ----
            GameObject imgObj = new GameObject($"Connection_{i}");
            imgObj.transform.SetParent(transform, false);

            var image = imgObj.AddComponent<SpriteRenderer>();
            image.sprite = sprite;
            image.sortingOrder = 3;
            image.color = nodeData.Connections[i] ? Color.green : Color.gray;

            Transform rt = image.transform;
            rt.localPosition = position;
            rt.localScale = new Vector2(.36f, .36f);

            // ---- Connection Line (only if true) ----
            if (!nodeData.Connections[i])
                continue;

            GameObject lineObj = new GameObject($"Line_{i}");
            lineObj.transform.SetParent(transform, false);

            LineRenderer lr = lineObj.AddComponent<LineRenderer>();
            lr.useWorldSpace = false;
            lr.positionCount = 2;

            lr.startWidth = 0.05f;
            lr.endWidth = 0.05f;

            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = Color.green;
            lr.endColor = Color.green;

            lr.SetPosition(0, Vector3.zero);              // center
            lr.SetPosition(1, rt.localPosition);          // exact icon position

            lr.sortingOrder = 2; // behind icon
        }
    }

    public override void Rotate()
    {
        if (nodeData.ItemShape == NodeType.Source) return;
        rotationindex++;
        StartCoroutine(
        RotateNodeToIndexCoroutine(rotationindex, duration, () =>
        {
            connectionChecker.RebuildConnections(row, coloumn);
        })
        );

        Debug.Log(isConnectedToSource);
        

    }
}

