using System;

public interface ISettingsView
{
    event Action<float> OnVolumeChanged;
    event Action<bool> OnSoundToggleChanged;
    event Action OnBackClicked;

    void SyncUI(float volume, bool isSoundEnabled);
}
