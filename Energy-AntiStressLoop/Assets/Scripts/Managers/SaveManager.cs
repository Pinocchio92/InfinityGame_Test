using UnityEngine;
using System.IO;

public static class SaveManager
{
    private static readonly string SaveFilePath =
        Path.Combine(Application.persistentDataPath, "save.json");

    public static GameSaveData Load()
    {
        if (!File.Exists(SaveFilePath))
        {
            Debug.Log("No save file found, creating default.");
            return new GameSaveData();
        }

        string json = File.ReadAllText(SaveFilePath);
        return JsonUtility.FromJson<GameSaveData>(json);
    }

    public static void Save(GameSaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SaveFilePath, json);
    }

    public static void Delete()
    {
        if (File.Exists(SaveFilePath))
            File.Delete(SaveFilePath);
    }
}