using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
   
    public bool DebugMode = true;
    public bool DoRandomRotationOnStart = true;
    private static GameManager instance = null;
    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<GameManager>();
            }
            return instance;
        }
    }
    public event Action<GameState> OnGameStateChanged;
    public event Action<LevelData> OnLevelDataLoaded;
    public GameState currentGameState { get; private set; }

    LevelData currentLevelData;
    #region MonoBehaviours
    private void Start()
    {
        OnGameStateChanged.Invoke(GameState.MainMenu);
    }
    #endregion
    public void InitializeLevel(int levelIndex)
    {
        currentLevelData = DataHandler.Instance.GetLevelData(levelIndex);
        OnLevelDataLoaded.Invoke(currentLevelData);
        SetGameState(GameState.LevelInProgress);
    }
    public void SetGameState(GameState state)
    {
        if (state != currentGameState)
        {
            currentGameState = state;
            OnGameStateChanged.Invoke(currentGameState);
        }
        if (state == GameState.LevelCompleted)
            if (currentLevelData.LevelID > DataHandler.Instance.SavedData.progress.highestLevelCompleted)
                    DataHandler.Instance.SavedData.progress.highestLevelCompleted = currentLevelData.LevelID;

    }
}


public enum GameState
{
    None = -1,
    MainMenu = 0,
    LevelSelection = 1,
    LevelInProgress = 2,
    LevelPaused = 3,
    LevelStopped = 4,
    LevelCompleted = 5
}