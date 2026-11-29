using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

public class SavesMenuController : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    private ISavesMenuView _view;

    [Inject]
    public void Construct(ISavesMenuView view)
    {
        _view = view;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (_view != null)
        {
            _view.OnSlotLoadClicked += HandleLoadSlot;
            _view.OnSlotDeleteClicked += HandleDeleteSlot;
            _view.OnBackClicked += BackToMenu;
            UpdateAllSlotsUI();
        }
    }

    private void OnDestroy()
    {
        if (_view != null)
        {
            _view.OnSlotLoadClicked -= HandleLoadSlot;
            _view.OnSlotDeleteClicked -= HandleDeleteSlot;
            _view.OnBackClicked -= BackToMenu;
        }
    }

    private void UpdateAllSlotsUI()
    {
        GameSaveData[] allSlots = new GameSaveData[SaveSystemService.TotalSlots];
        Texture2D[] allScreenshots = new Texture2D[SaveSystemService.TotalSlots];

        for (int i = 0; i < SaveSystemService.TotalSlots; i++)
        {
            allSlots[i] = SaveSystemService.LoadSlotMetadata(i);
            allScreenshots[i] = allSlots[i].isEmpty ? null : SaveSystemService.LoadSlotScreenshot(i);
        }

        _view.RefreshSlots(allSlots, allScreenshots);
    }

    private void HandleLoadSlot(int slotIndex)
    {
        GameSaveData data = SaveSystemService.LoadSlotMetadata(slotIndex);
        if (data.isEmpty) return;

        SaveSystemService.PendingLoadSlotIndex = slotIndex;

        if (Application.CanStreamedLevelBeLoaded(data.sceneName))
            SceneManager.LoadScene(data.sceneName);
        else
            Debug.LogWarning($"—цена '{data.sceneName}' не добавлена в Build Settings!");
    }

    private void HandleDeleteSlot(int slotIndex)
    {
        SaveSystemService.DeleteSlot(slotIndex);
        UpdateAllSlotsUI();
    }

    private void BackToMenu()
    {
        if (Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
            SceneManager.LoadScene(mainMenuSceneName);
    }
}
