using UnityEngine;

[CreateAssetMenu(menuName = "Grid/Grid Item Preset")]
public class GridItemPreset : ScriptableObject
{
    public NodeType Type;             // Source / Connection / Consumer
    public bool[] Connections;
    public Sprite Sprite;                // UI / editor preview
}