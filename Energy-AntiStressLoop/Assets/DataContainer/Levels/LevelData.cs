using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameLevelData", menuName = "AntriStressLoop/Level")]
public class LevelData : ScriptableObject
{
    public int LevelID;
    //[HideInInspector]
    public int Rows;
    //[HideInInspector]
    public int Columns;
    public GridType GridType;
    public GameObject Prefab;
    //[HideInInspector]
    public GridItem[] NodeData;
    [Header("Editor Only")]
    public GridItemPalette Palette; // Assign in Inspector
}
[Serializable]
public class GridItem
{
    public string Name;
    public NodeData Node;
    public int RotationIndex; //Represents starting rotation of the node at the begining of level
}

