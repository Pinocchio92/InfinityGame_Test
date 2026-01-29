using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataHandler : MonoBehaviour
{
    public GameSaveData SavedData { get; private set; }
    private static DataHandler instance = null;
    public static DataHandler Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<DataHandler>();
            }
            return instance;
        }
    }
    [SerializeField]
    GameLevels gameLeveldata;

    private void Awake()
    {
        SavedData = SaveManager.Load();
    }
    private void OnApplicationPause(bool pause)
    {
        if (pause)
            SaveManager.Save(SavedData);
    }

    private void OnApplicationQuit()
    {
        SaveManager.Save(SavedData);
    }
    public LevelData GetLevelData(int levelIndex)
    {
        return gameLeveldata.Levels[levelIndex];
    }
    public int GetLevelCount()
    {
        return gameLeveldata.Levels.Count;
    }
}
