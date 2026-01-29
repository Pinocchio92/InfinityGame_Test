using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.EventSystems.EventTrigger;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource backgroundSource;
    [SerializeField] private AudioSource eventSource;

    [Header("Background Music")]
    [SerializeField] private AudioClip backgroundMusic;

    [Header("Event Sounds")]
    [SerializeField] private SoundEntry[] eventSounds;

    private Dictionary<SoundType, SoundEntry> soundLookup;
    SoundSettings settings;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        soundLookup = new Dictionary<SoundType, SoundEntry>();
        foreach (var entry in eventSounds)
        {
            soundLookup[entry.soundType] = entry;
        }

        
    }
    private void Start()
    {
        settings = DataHandler.Instance.SavedData.soundSettings;

        if (settings != null && settings.musicEnabled)
            PlayBackground();
    }

    public void PlayBackground()
    {
        if (backgroundMusic == null) return;

        backgroundSource.clip = backgroundMusic;
        backgroundSource.loop = true;
        backgroundSource.Play();
    }

    public void StopBackground()
    {
        backgroundSource.Stop();
    }

    public void PlaySound(SoundType soundType, float volume = 1f)
    {
        if (!soundLookup.TryGetValue(soundType, out var entry) || !settings.sfxEnabled)
            return;

        if (entry.clip != null)
            eventSource.PlayOneShot(entry.clip, volume);

        if (entry.vibrate)
            TriggerVibration();
    }

    private void TriggerVibration()
    {
#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }
}

public enum SoundType
{
    None,
    ConnectionMade,
    LevelComplete,
}

[System.Serializable]
public class SoundEntry
{
    public SoundType soundType;
    public AudioClip clip;
    [Header("Haptics")]
    public bool vibrate;
}