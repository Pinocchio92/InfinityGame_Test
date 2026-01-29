using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using System.Linq;

[CustomEditor(typeof(LevelData),false)]
[CanEditMultipleObjects]
[System.Serializable]
public class LevelDesigner : Editor
{

    private LevelData data;

    private int selectedPresetIndex = 0; // editor-only

    private static LevelData copiedLevelData = null;
    private void OnEnable()
    {
        
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        DrawGrid();

        GUILayout.Space(10);

        DrawCopyPasteButtons(data);
    }

    private void DrawGrid()
    {
        data = (LevelData)target;
        EditorGUI.BeginChangeCheck();

        int newRows = EditorGUILayout.IntField("Rows", data.Rows);
        int newCols = EditorGUILayout.IntField("Columns", data.Columns);

        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(data, "Change Grid Size");

            int oldRows = data.Rows;
            int oldCols = data.Columns;

            data.Rows = Mathf.Max(1, newRows);
            data.Columns = Mathf.Max(1, newCols);

            ResizeNodeData(data, oldRows, oldCols);

            EditorUtility.SetDirty(data);
        }

        GUILayout.Space(10);
        EditorGUILayout.Space(50);

        LevelGridDrawer.DrawGrid(data);

        GUILayout.Space(10);

        // If a cell is selected, show the Node selection panel
        if (LevelGridDrawer.SelectedIndex >= 0 &&
            LevelGridDrawer.SelectedIndex < data.NodeData.Length)
        {
            DrawNodeSelectorWithArrows(LevelGridDrawer.SelectedIndex);

            GUILayout.Space(5);
            DrawRotationEditor(LevelGridDrawer.SelectedIndex); // rotation editor
        }

        EditorGUILayout.TextArea("With more time we could have extended the Editor UI to populate data in better way but at the moment we have be care full filling the data in grid. Make sure that rows and coloumn matches the data.");
        
    }

    private void DrawNodeSelectorWithArrows(int selectedIndex)
    {
        GUILayout.Label($"Editing Cell {selectedIndex}:", EditorStyles.boldLabel);

        GridItem currentItem = data.NodeData[selectedIndex];

        if (data.Palette == null || data.Palette.Items == null || data.Palette.Items.Count == 0)
        {
            EditorGUILayout.HelpBox("Palette is missing or empty", MessageType.Warning);
            return;
        }

        List<GridItemPreset> presets = data.Palette.Items;

        // Build display names
        string[] presetNames = presets.Select(p => p.name).ToArray();

        // Determine current preset index
        //if (currentItem != null && currentItem.Node != null)
        //{
        //    int foundIndex = presets.IndexOf(currentItem);
        //    selectedPresetIndex = foundIndex >= 0 ? foundIndex : 0;
        //}
        //else
        //{
        //    selectedPresetIndex = 0;
        //}

        GUILayout.BeginHorizontal();

        // Left arrow
        if (GUILayout.Button("<", GUILayout.Width(25)))
        {
            selectedPresetIndex =
                (selectedPresetIndex - 1 + presets.Count) % presets.Count;
            AssignPresetToCell(selectedIndex, presets[selectedPresetIndex]);
        }

        // Dropdown
        int newPresetIndex =
            EditorGUILayout.Popup(selectedPresetIndex, presetNames);

        if (newPresetIndex != selectedPresetIndex)
        {
            selectedPresetIndex = newPresetIndex;
            AssignPresetToCell(selectedIndex, presets[selectedPresetIndex]);
        }

        // Right arrow
        if (GUILayout.Button(">", GUILayout.Width(25)))
        {
            selectedPresetIndex =
                (selectedPresetIndex + 1) % presets.Count;
            AssignPresetToCell(selectedIndex, presets[selectedPresetIndex]);
        }

        GUILayout.EndHorizontal();
    }

    private void AssignPresetToCell(int index, GridItemPreset preset)
    {
        if (data.NodeData[index] == null)
            data.NodeData[index] = new GridItem();

        data.NodeData[index].Node.Connections = preset.Connections;
        data.NodeData[index].Node.Sprite = preset.Sprite;
        data.NodeData[index].Node.ItemShape = preset.Type;
        data.NodeData[index].RotationIndex = 0;

        EditorUtility.SetDirty(data);
    }

    private void DrawRotationEditor(int selectedIndex)
    {
        GridItem currentItem = data.NodeData[selectedIndex];
        if (currentItem == null) return;

        int maxRotations =
            GridDirectionUtility.GetDirectionCount(data.GridType);

        GUILayout.Label("Rotation:", EditorStyles.boldLabel);

        GUILayout.BeginHorizontal();

        // Rotate left
        if (GUILayout.Button("<", GUILayout.Width(25)))
        {
            Undo.RecordObject(data, "Decrease Rotation");

            currentItem.RotationIndex =
                (currentItem.RotationIndex - 1 + maxRotations) % maxRotations;

            EditorUtility.SetDirty(data);
        }

        GUILayout.Label(
            $"{currentItem.RotationIndex} / {maxRotations - 1}",
            GUILayout.Width(70),
            GUILayout.Height(20)
        );

        // Rotate right
        if (GUILayout.Button(">", GUILayout.Width(25)))
        {
            Undo.RecordObject(data, "Increase Rotation");

            currentItem.RotationIndex =
                (currentItem.RotationIndex + 1) % maxRotations;

            EditorUtility.SetDirty(data);
        }

        GUILayout.EndHorizontal();
    }

    private void ResizeNodeData(LevelData data, int oldRows, int oldCols)
    {
        int newSize = data.Rows * data.Columns;

        GridItem[] newArray = new GridItem[newSize];

        for (int r = 0; r < Mathf.Min(oldRows, data.Rows); r++)
        {
            for (int c = 0; c < Mathf.Min(oldCols, data.Columns); c++)
            {
                int oldIndex = r * oldCols + c;
                int newIndex = r * data.Columns + c;

                newArray[newIndex] = data.NodeData[oldIndex];
            }
        }

        // Initialize empty cells
        for (int i = 0; i < newArray.Length; i++)
        {
            if (newArray[i] == null)
                newArray[i] = new GridItem() {RotationIndex = 0, Node = new NodeData() { ItemShape = NodeType.None, Connections = new bool[360/(int)data.GridType] } };
        }

        data.NodeData = newArray;
    }

    private void DrawCopyPasteButtons(LevelData targetLevel)
    {
        GUILayout.BeginHorizontal();

        // Copy
        if (GUILayout.Button("Copy Level"))
        {
            copiedLevelData = CreateDeepCopy(targetLevel);
            Debug.Log($"Level {targetLevel.LevelID} copied!");
        }

        // Paste
        GUI.enabled = copiedLevelData != null; // disable if nothing copied
        if (GUILayout.Button("Paste Level"))
        {
            if (copiedLevelData != null)
            {
                Undo.RecordObject(targetLevel, "Paste Level Data");

                // Replace all fields
                targetLevel.LevelID = copiedLevelData.LevelID;
                targetLevel.Rows = copiedLevelData.Rows;
                targetLevel.Columns = copiedLevelData.Columns;
                targetLevel.NodeData = copiedLevelData.NodeData.Select(CloneGridItem).ToArray();

                EditorUtility.SetDirty(targetLevel);
                Debug.Log($"Level {targetLevel.LevelID} pasted!");
            }
        }
        GUI.enabled = true;

        GUILayout.EndHorizontal();
    }

    private LevelData CreateDeepCopy(LevelData original)
    {
        LevelData copy = ScriptableObject.CreateInstance<LevelData>();
        copy.LevelID = original.LevelID;
        copy.Rows = original.Rows;
        copy.Columns = original.Columns;
        copy.NodeData = original.NodeData.Select(CloneGridItem).ToArray();
        return copy;
    }

    private static GridItem CloneGridItem(GridItem original)
    {
        if (original == null) return null;

        return new GridItem
        {
            Name = original.Name,
            RotationIndex = original.RotationIndex,
            Node = original.Node != null
                ? new NodeData
                {
                    ItemShape = original.Node.ItemShape,
                    Sprite = original.Node.Sprite,
                    Connections = original.Node.Connections?.ToArray() ?? null
                }
                : null
        };
    }


}
