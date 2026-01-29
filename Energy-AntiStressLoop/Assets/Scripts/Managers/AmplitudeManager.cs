using UnityEngine;
// Remove this line: using Amplitude;

public class AmplitudeManager : MonoBehaviour
{
    public static AmplitudeManager Instance;

    [SerializeField] private string amplitudeApiKey = "cc3dea97237e95758eca0c22f800b6ce";

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeAmplitude();
    }

    private void InitializeAmplitude()
    {
        Amplitude amplitude = Amplitude.getInstance();
        amplitude.init(amplitudeApiKey);
    }

    // Example method for logging an event
    public void LogEvent(string eventName)
    {
        Amplitude.Instance.logEvent(eventName);
    }
}