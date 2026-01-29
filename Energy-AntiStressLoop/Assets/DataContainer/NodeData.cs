using System;
using UnityEngine;

[Serializable]
public class NodeData
{
    public string Name;
    public NodeType ItemShape;
    public Sprite Sprite;
    public bool[] Connections; //Top Clockwise i.e Square Top righte botton left
}
[Serializable]
public enum NodeType
{
    None = -1,
    Source = 0,
    Connection =1,
    Consumer = 2
}

public enum GridType
{
    Square = 90,
    Hexagon = 60,
}