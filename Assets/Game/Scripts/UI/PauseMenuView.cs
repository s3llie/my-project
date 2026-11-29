using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PauseMenuView : MonoBehaviour, IPauseMenuView
{
    [Header("Панели внутри Canvas паузы")]
    [SerializeField] private GameObject mainPausePanel;
    [SerializeField] private GameObject confirmExitPanel;
    [SerializeField] private GameObject selectSlotPanel;

    [Header("Кнопки главной панели паузы")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitToMenuButton;
    [SerializeField] private Button exitGameButton;

    [Header("Окно подтверждения выхода")]
    [SerializeField] private TextMeshProUGUI confirmTitleText;
    [SerializeField] private Button saveAndExitButton;
    [SerializeField] private Button exitWithoutSaveButton;
    [SerializeField] private Button cancelConfirmButton;

    [Header("Панель выбора слота (4 слота)")]
    [SerializeField] private SaveSlotUI[] saveSlots = new SaveSlotUI[4];
    [SerializeField] private Button cancelSlotSelectButton;

    public bool IsOpen { get; private set; }

    public event Action OnResumeClicked;
    public event Action OnSettingsClicked;
    public event Action OnExitToMenuClicked;
    public event Action OnExitGameClicked;

    public event Action OnConfirmSaveClicked;
    public event Action OnConfirmWithoutSaveClicked;
    public event Action OnCancelConfirmClicked;

    public event Action<int> OnSaveToSlotClicked;
    public event Action OnCancelSlotSelectClicked;

    private void Awake()
    {
        if (resumeButton != null) resumeButton.onClick.AddListener(() => OnResumeClicked?.Invoke());
        if (settingsButton != null) settingsButton.onClick.AddListener(() => OnSettingsClicked?.Invoke());
        if (exitToMenuButton != null) exitToMenuButton.onClick.AddListener(() => OnExitToMenuClicked?.Invoke());
        if (exitGameButton != null) exitGameButton.onClick.AddListener(() => OnExitGameClicked?.Invoke());

        if (saveAndExitButton != null) saveAndExitButton.onClick.AddListener(() => OnConfirmSaveClicked?.Invoke());
        if (exitWithoutSaveButton != null) exitWithoutSaveButton.onClick.AddListener(() => OnConfirmWithoutSaveClicked?.Invoke());
        if (cancelConfirmButton != null) cancelConfirmButton.onClick.AddListener(() => OnCancelConfirmClicked?.Invoke());

        if (cancelSlotSelectButton != null) cancelSlotSelectButton.onClick.AddListener(() => OnCancelSlotSelectClicked?.Invoke());

        if (saveSlots != null)
        {
            for (int i = 0; i < saveSlots.Length; i++)
            {
                if (saveSlots[i] == null || saveSlots[i].loadButton == null) continue;
                int index = i;
                saveSlots[i].loadButton.onClick.AddListener(() => OnSaveToSlotClicked?.Invoke(index));
            }
        }

        HideAll();
    }

    public void ShowMainPause()
    {
        IsOpen = true;
        if (mainPausePanel != null) mainPausePanel.SetActive(true);
        if (confirmExitPanel != null) confirmExitPanel.SetActive(false);
        if (selectSlotPanel != null) selectSlotPanel.SetActive(false);
    }

    public void ShowExitConfirmation(string title)
    {
        IsOpen = true;
        if (confirmTitleText != null) confirmTitleText.text = title;
        if (mainPausePanel != null) mainPausePanel.SetActive(false);
        if (confirmExitPanel != null) confirmExitPanel.SetActive(true);
        if (selectSlotPanel != null) selectSlotPanel.SetActive(false);
    }

    public void ShowSlotSelection(GameSaveData[] slotsData, Texture2D[] screenshots)
    {
        IsOpen = true;
        if (mainPausePanel != null) mainPausePanel.SetActive(false);
        if (confirmExitPanel != null) confirmExitPanel.SetActive(false);
        if (selectSlotPanel != null) selectSlotPanel.SetActive(true);

        for (int i = 0; i < saveSlots.Length; i++)
        {
            if (i >= slotsData.Length || saveSlots[i] == null) continue;

            GameSaveData data = slotsData[i];
            SaveSlotUI ui = saveSlots[i];

            if (ui.slotTitleText != null)
                ui.slotTitleText.text = $"СЛОТ {i + 1}";

            if (ui.loadButton != null)
                ui.loadButton.interactable = true;

            if (ui.deleteButton != null)
                ui.deleteButton.gameObject.SetActive(false);

            if (data.isEmpty)
            {
                if (ui.dateText != null) ui.dateText.text = "Пустой слот";
                if (ui.previewImage != null)
                {
                    ui.previewImage.texture = null;
                    ui.previewImage.color = new Color(0.1f, 0.1f, 0.1f, 0.6f);
                }
            }
            else
            {
                if (ui.dateText != null) ui.dateText.text = data.saveTimestamp;
                if (ui.previewImage != null)
                {
                    ui.previewImage.texture = screenshots[i];
                    ui.previewImage.color = Color.white;
                }
            }
        }
    }

    public void HideAll()
    {
        IsOpen = false;
        if (mainPausePanel != null) mainPausePanel.SetActive(false);
        if (confirmExitPanel != null) confirmExitPanel.SetActive(false);
        if (selectSlotPanel != null) selectSlotPanel.SetActive(false);
    }
}
