using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameLevelDataContainer", menuName = "AntriStressLoop/LevelDataContainer")]
public class GameLevels : ScriptableObject
{
    public List<LevelData> Levels;
}