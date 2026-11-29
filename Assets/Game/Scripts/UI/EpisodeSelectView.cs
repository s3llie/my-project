using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[Serializable]
public class EpisodeButtonSlot
{
    public int episodeNumber = 1;
    public string episodeTitle = "Эпизод 1";
    public string sceneName = "Game";
    public Button button;
    public TextMeshProUGUI labelText;
}

public interface IEpisodeSelectView
{
    event Action<string> OnEpisodeSelected;
    event Action OnBackClicked;
    void SetupEpisodes(int maxUnlockedEpisode);
}

public class EpisodeSelectView : MonoBehaviour, IEpisodeSelectView
{
    [Header("Кнопки эпизодов")]
    [SerializeField] private EpisodeButtonSlot[] episodeSlots;

    [Header("Кнопка возврата в меню")]
    [SerializeField] private Button backButton;

    public event Action<string> OnEpisodeSelected;
    public event Action OnBackClicked;

    private void Awake()
    {
        if (backButton != null)
            backButton.onClick.AddListener(() => OnBackClicked?.Invoke());
    }

    public void SetupEpisodes(int maxUnlockedEpisode)
    {
        if (episodeSlots == null) return;

        foreach (var slot in episodeSlots)
        {
            if (slot.button == null) continue;

            bool isUnlocked = slot.episodeNumber <= maxUnlockedEpisode;
            slot.button.interactable = isUnlocked;

            if (slot.labelText != null)
            {
                slot.labelText.text = isUnlocked
                    ? slot.episodeTitle
                    : $"{slot.episodeTitle} (Закрыто)";
            }

            slot.button.onClick.RemoveAllListeners();
            if (isUnlocked)
            {
                string targetScene = slot.sceneName;
                slot.button.onClick.AddListener(() => OnEpisodeSelected?.Invoke(targetScene));
            }
        }
    }
}
