using UnityEngine;

public static class AudioSettingsService
{
    private const string VolumeKey = "MasterVolume";
    private const string SoundEnabledKey = "MasterSoundEnabled";
    public static bool IsOpenedFromPause = false;
    public static bool IsOpenedFromRadio = false;

    public static float Volume => PlayerPrefs.GetFloat(VolumeKey, 1f);
    public static bool IsSoundEnabled => PlayerPrefs.GetInt(SoundEnabledKey, 1) == 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedSettingsOnStartup()
    {
        ApplyVolume();
    }

    public static void SetVolume(float value)
    {
        float clamped = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(VolumeKey, clamped);

        bool shouldBeEnabled = clamped > 0.001f;
        PlayerPrefs.SetInt(SoundEnabledKey, shouldBeEnabled ? 1 : 0);

        PlayerPrefs.Save();
        ApplyVolume();
    }

    public static void SetSoundEnabled(bool isEnabled)
    {
        PlayerPrefs.SetInt(SoundEnabledKey, isEnabled ? 1 : 0);

        if (isEnabled && Volume <= 0.001f)
        {
            PlayerPrefs.SetFloat(VolumeKey, 1f);
        }

        PlayerPrefs.Save();
        ApplyVolume();
    }

    private static void ApplyVolume()
    {
        AudioListener.volume = IsSoundEnabled ? Volume : 0f;
    }
}
