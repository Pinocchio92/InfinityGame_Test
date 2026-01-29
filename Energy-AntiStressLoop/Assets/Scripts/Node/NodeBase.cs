using System;
using System.Collections;
using UnityEngine;

public abstract class NodeBase : MonoBehaviour, IRotateAbleItem
{
    protected IConnectionChecker connectionChecker;
    protected NodeData nodeData;
    protected int rotationindex;
    protected int sides;
    protected bool isConnectedToSource;//represents if highlightes
    protected bool hasDisconnected;

    [SerializeField]
    protected SpriteRenderer renderer;

    public NodeData NodeData
    {
        get { return nodeData; }
        private set { nodeData = value; }
    }

    public int RotationIndex
    {
        get { return rotationindex; }
        private set { rotationindex = value; }
    }
    public bool IsConnectedToSource
    {
        get { return isConnectedToSource; }
        set { isConnectedToSource = value; }
    }

    public int row { get; protected set; }
    public int coloumn { get; protected set; }
    public abstract void InitializeCell(IConnectionChecker _connectionChecker, int _row = -1, int _col = -1, NodeData _data = null, int _rotationIndex = 0);
    public abstract void Rotate();

    public IEnumerator RotateNodeToIndexCoroutine(
       int _rotationIndex,
       float _duration,
        Action onComplete = null
   )
    {
        int steps = 360 / sides;
        if (steps <= 0)
            yield break;

        // Clamp / wrap index safely
        _rotationIndex = ((_rotationIndex % steps) + steps) % steps;

        float stepAngle = -steps;
        float targetZ = _rotationIndex * stepAngle;

        float startZ = transform.localEulerAngles.z;
        float elapsed = 0f;

        while (elapsed < _duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _duration);

            float z = Mathf.LerpAngle(startZ, targetZ, t);
            transform.localEulerAngles = new Vector3(0f, 0f, z);

            yield return null;
        }

        // Snap exactly to target
        transform.localEulerAngles = new Vector3(0f, 0f, targetZ);
        onComplete?.Invoke();
    }

    protected void SetInitialRotation( bool doRandom)
    {
        if (doRandom)
            rotationindex = UnityEngine.Random.Range(0, sides);
        float targetZ = rotationindex * -360 / sides;
        transform.localEulerAngles = new Vector3(0f, 0f, targetZ);
    }

    public static bool[] GetRotatedConnections(bool[] _baseCon , int _rotation)
    {
        int n = _baseCon.Length;
        bool[] rotated = new bool[n];

        _rotation = ((_rotation % n) + n) % n; // safe wrap

        for (int i = 0; i < n; i++)
            rotated[(i + _rotation) % n] = _baseCon[i];

        return rotated;
    }

    internal void UpdateHighlight()
    {
        if (renderer!= null)
        {
            renderer.color = isConnectedToSource ? Color.green : Color.gray;
        }
        if (!isConnectedToSource && !hasDisconnected)
            hasDisconnected = true;
            
        if (nodeData.ItemShape == NodeType.Consumer && isConnectedToSource )
        {
            if (hasDisconnected)
            {
                SoundManager.Instance.PlaySound(SoundType.ConnectionMade);
                hasDisconnected = false;
            }
            connectionChecker.ValidateAllCircuits();
        }
    }
}
