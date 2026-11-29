using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsView : MonoBehaviour, ISettingsView
{
    [Header("Ёлементы управлени€ звуком")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TextMeshProUGUI volumePercentText;
    [SerializeField] private Toggle soundEnabledToggle;

    [Header(" нопка возврата")]
    [SerializeField] private Button backButton;

    public event Action<float> OnVolumeChanged;
    public event Action<bool> OnSoundToggleChanged;
    public event Action OnBackClicked;

    private void Awake()
    {
        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.onValueChanged.AddListener(val =>
            {
                OnVolumeChanged?.Invoke(val);
            });
        }

        if (soundEnabledToggle != null)
        {
            soundEnabledToggle.onValueChanged.AddListener(isEnabled =>
            {
                OnSoundToggleChanged?.Invoke(isEnabled);
            });
        }

        if (backButton != null)
            backButton.onClick.AddListener(() => OnBackClicked?.Invoke());
    }

    public void SyncUI(float volume, bool isSoundEnabled)
    {
        if (volumeSlider != null)
            volumeSlider.SetValueWithoutNotify(volume);

        if (soundEnabledToggle != null)
            soundEnabledToggle.SetIsOnWithoutNotify(isSoundEnabled);

        if (volumePercentText != null)
            volumePercentText.text = isSoundEnabled ? $"{Mathf.RoundToInt(volume * 100)}%" : "0%";
    }
}