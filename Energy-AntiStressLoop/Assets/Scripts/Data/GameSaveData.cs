using System;

[Serializable]
public class GameSaveData
{
    public SoundSettings soundSettings;
    public ProgressData progress;

    public GameSaveData()
    {
        soundSettings = new SoundSettings();
        progress = new ProgressData();
    }
}

[Serializable]
public class SoundSettings
{
    public bool musicEnabled = true;
    public bool sfxEnabled = true;
    public bool hapticsEnabled = true;
}

[Serializable]
public class ProgressData
{
    public int highestLevelCompleted = 0;
}