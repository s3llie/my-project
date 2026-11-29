using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class MainMenuView : MonoBehaviour, IMainMenuView
{
    [Header("Кнопки главного меню")]
    [SerializeField] private Button _startButton;
    [SerializeField] private TextMeshProUGUI _startButtonText;
    [SerializeField] private Button _savesButton;
    [SerializeField] private Button _achievementsButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _exitButton;

    public event Action OnStartOrNewGameClicked;
    public event Action OnSavesClicked;
    public event Action OnAchievementsClicked;
    public event Action OnSettingsClicked;
    public event Action OnExitClicked;

    private void Awake()
    {
        if (_startButton != null)
            _startButton.onClick.AddListener(() => OnStartOrNewGameClicked?.Invoke());

        if (_savesButton != null)
            _savesButton.onClick.AddListener(() => OnSavesClicked?.Invoke());

        if (_achievementsButton != null)
            _achievementsButton.onClick.AddListener(() => OnAchievementsClicked?.Invoke());

        if (_settingsButton != null)
            _settingsButton.onClick.AddListener(() => OnSettingsClicked?.Invoke());

        if (_exitButton != null)
            _exitButton.onClick.AddListener(() => OnExitClicked?.Invoke());
    }

    public void UpdateStartButtonLabel(bool hasPlayedBefore)
    {
        if (_startButtonText != null)
        {
            _startButtonText.text = hasPlayedBefore ? "НОВАЯ ИГРА" : "СТАРТ";
        }
    }
}
