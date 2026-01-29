using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class UIController : MonoBehaviour
{
    [SerializeField]
    GameObject MainMenuScreen;
    [SerializeField]
    GameObject LevelScreen;
    [SerializeField]
    GameObject GameScreen;
    [SerializeField]
    GameObject LevelFinishScreen;
    [SerializeField]
    Transform LevelViewContainer;

    Button[] lvlButtons;
    private void OnEnable()
    {

        GameManager.Instance.OnGameStateChanged += Instance_OnGameStateChanged;
        //GameManager.Instance.OnLevelDataLoaded += Instance_OnLevelDataLoaded;
    }
    private void OnDisable()
    {

        GameManager.Instance.OnGameStateChanged -= Instance_OnGameStateChanged;
        // GameManager.Instance.OnLevelDataLoaded += Instance_OnLevelDataLoaded;
    }
    private void Start()
    {
        LoadLevels();
    }
    void LoadLevels()
    {
        lvlButtons = new Button[DataHandler.Instance.GetLevelCount()];
        for (int i = 0; i < DataHandler.Instance.GetLevelCount(); i++)
        {
            var level = Instantiate(LevelViewContainer.GetChild(0), LevelViewContainer);
            level.transform.GetChild(0).GetComponent<TMPro.TMP_Text>().text = "Level " + (i + 1);
            level.gameObject.SetActive(true);
            if (level.TryGetComponent<Button>(out var btn))
            {
                lvlButtons[i] = btn;
            }  
        }
        UpdateLevelBtns();
    }
    void UpdateLevelBtns()
    {
        for (int i = 0; i < lvlButtons.Length; i++)
        {
            if (i > DataHandler.Instance.SavedData.progress.highestLevelCompleted+1)
                lvlButtons[i].interactable = false;
            else
                lvlButtons[i].interactable = true;
        }
    }

    private void Instance_OnGameStateChanged(GameState state)
    {
        switch (state)
        {
            case GameState.None:
                break;
            case GameState.MainMenu:
                MainMenuScreen.SetActive(true);
                LevelScreen.SetActive(false);
                GameScreen.SetActive(false);
                LevelFinishScreen.SetActive(false);
                break;
            case GameState.LevelSelection:
                UpdateLevelBtns();
                MainMenuScreen.SetActive(false);
                LevelScreen.SetActive(true);
                GameScreen.SetActive(false);
                LevelFinishScreen.SetActive(false);
                break;
            case GameState.LevelInProgress:
                MainMenuScreen.SetActive(false);
                LevelScreen.SetActive(false);
                GameScreen.SetActive(true);
                LevelFinishScreen.SetActive(false);
                break;
            case GameState.LevelPaused:
                break;
            case GameState.LevelCompleted:
                MainMenuScreen.SetActive(false);
                LevelScreen.SetActive(false);
                GameScreen.SetActive(false);
                LevelFinishScreen.SetActive(true);
                break;
            default:
                break;
        }
    }
    public void OnStartGameButtonClick()
    {
        GameManager.Instance.SetGameState(GameState.LevelSelection);
    }
    public void OnLevelSelected(Transform T)
    {
        GameManager.Instance.InitializeLevel(T.GetSiblingIndex() - 1);
    }
    public void OnBackButtonClick()
    {
        GameManager.Instance.SetGameState(GameState.LevelStopped);
        MainMenuScreen.SetActive(true);
        LevelScreen.SetActive(false);
        GameScreen.SetActive(false);

    }

    #region ActionCallbacks



    #endregion

}
