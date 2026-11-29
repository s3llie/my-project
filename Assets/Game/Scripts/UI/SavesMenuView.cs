using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SavesMenuView : MonoBehaviour, ISavesMenuView
{
    [Header("4 слота сохранений")]
    [SerializeField] private SaveSlotUI[] slotUIs = new SaveSlotUI[4];

    [Header("Кнопка возврата в меню")]
    [SerializeField] private Button backButton;

    public event Action<int> OnSlotLoadClicked;
    public event Action<int> OnSlotDeleteClicked;
    public event Action OnBackClicked;

    private void Awake()
    {
        if (backButton != null)
            backButton.onClick.AddListener(() => OnBackClicked?.Invoke());

        if (slotUIs == null) return;

        for (int i = 0; i < slotUIs.Length; i++)
        {
            if (slotUIs[i] == null) continue;

            int index = i;
            if (slotUIs[i].loadButton != null)
                slotUIs[i].loadButton.onClick.AddListener(() => OnSlotLoadClicked?.Invoke(index));

            if (slotUIs[i].deleteButton != null)
                slotUIs[i].deleteButton.onClick.AddListener(() => OnSlotDeleteClicked?.Invoke(index));
        }
    }

    public void RefreshSlots(GameSaveData[] slotsData, Texture2D[] screenshots)
    {
        for (int i = 0; i < slotUIs.Length; i++)
        {
            if (i >= slotsData.Length) break;

            GameSaveData data = slotsData[i];
            SaveSlotUI ui = slotUIs[i];

            if (ui.slotTitleText != null)
                ui.slotTitleText.text = $"СЛОТ {i + 1}";

            if (data.isEmpty)
            {
                if (ui.dateText != null)
                    ui.dateText.text = "Пусто";

                if (ui.previewImage != null)
                {
                    ui.previewImage.texture = null;
                    ui.previewImage.color = new Color(0.1f, 0.1f, 0.1f, 0.6f);
                }

                if (ui.loadButton != null)
                    ui.loadButton.interactable = false;

                if (ui.deleteButton != null)
                    ui.deleteButton.gameObject.SetActive(false);
            }
            else
            {
                if (ui.dateText != null)
                    ui.dateText.text = data.saveTimestamp;

                if (ui.previewImage != null)
                {
                    ui.previewImage.texture = screenshots[i];
                    ui.previewImage.color = Color.white;
                }

                if (ui.loadButton != null)
                    ui.loadButton.interactable = true;

                if (ui.deleteButton != null)
                    ui.deleteButton.gameObject.SetActive(true);
            }
        }
    }
}
