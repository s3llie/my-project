using Game.Scripts.Core;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Zenject;

public class PauseMenuController : MonoBehaviour
{
    [Header("Настройки сцен")]
    [SerializeField] private string episodeTitle = "Эпизод 1";
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";
    [SerializeField] private string settingsSceneName = "SettingsScene";

    private enum PendingExitAction { None, ToMainMenu, QuitGame }
    private PendingExitAction _pendingAction = PendingExitAction.None;
    private bool _wasPlayerFreeLastFrame = false;

    private IPauseMenuView _view;
    private IPlayerMovement _playerMovement;
    private ICrosshairView _crosshairView;
    private IStoryProgressService _storyService;
    private IDialogueService _dialogueService;
    private INoteView _noteView;

    [Inject]
    public void Construct(
        IPauseMenuView view,
        IPlayerMovement playerMovement,
        ICrosshairView crosshairView,
        IStoryProgressService storyService,
        IDialogueService dialogueService,
        INoteView noteView)
    {
        _view = view;
        _playerMovement = playerMovement;
        _crosshairView = crosshairView;
        _storyService = storyService;
        _dialogueService = dialogueService;
        _noteView = noteView;
    }

    private void Start()
    {
        if (_view != null)
        {
            _view.OnResumeClicked += ResumeGame;
            _view.OnSettingsClicked += OpenSettings;
            _view.OnExitToMenuClicked += AskExitToMenu;
            _view.OnExitGameClicked += AskQuitGame;

            _view.OnConfirmSaveClicked += OpenSlotSelector;
            _view.OnConfirmWithoutSaveClicked += ExecuteExitWithoutSave;
            _view.OnCancelConfirmClicked += ReturnToMainPause;

            _view.OnSaveToSlotClicked += SaveAndExit;
            _view.OnCancelSlotSelectClicked += ReturnToMainPause;
        }
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f; 

        if (_view != null)
        {
            _view.OnResumeClicked -= ResumeGame;
            _view.OnSettingsClicked -= OpenSettings;
            _view.OnExitToMenuClicked -= AskExitToMenu;
            _view.OnExitGameClicked -= AskQuitGame;

            _view.OnConfirmSaveClicked -= OpenSlotSelector;
            _view.OnConfirmWithoutSaveClicked -= ExecuteExitWithoutSave;
            _view.OnCancelConfirmClicked -= ReturnToMainPause;

            _view.OnSaveToSlotClicked -= SaveAndExit;
            _view.OnCancelSlotSelectClicked -= ReturnToMainPause;
        }
    }


    private void Update()
    {
        bool isPlayerFreeNow = (_playerMovement is MonoBehaviour pm && pm.enabled)
                               && (_dialogueService == null || !_dialogueService.IsDialogueRunning)
                               && (_noteView == null || !_noteView.IsOpen);

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (_view != null && _view.IsOpen)
            {
                ResumeGame();
                _wasPlayerFreeLastFrame = false;
                return;
            }

            if (isPlayerFreeNow && _wasPlayerFreeLastFrame)
            {
                PauseGame();
            }
        }

        _wasPlayerFreeLastFrame = isPlayerFreeNow;
    }


    public void PauseGame()
    {
        Time.timeScale = 0f;
        if (_playerMovement != null) _playerMovement.ToggleControls(false);
        if (_crosshairView != null) _crosshairView.SetVisible(false);

        var es = FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>(FindObjectsInactive.Include);
        if (es != null)
        {
            es.gameObject.SetActive(true);
            es.enabled = true;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        _view.ShowMainPause();
    }


    public void ResumeGame()
    {
        _pendingAction = PendingExitAction.None;
        _view.HideAll();

        Time.timeScale = 1f;
        if (_crosshairView != null) _crosshairView.SetVisible(true);
        if (_playerMovement != null) _playerMovement.ToggleControls(true);
    }

    private void OpenSettings()
    {
        if (UnityEngine.EventSystems.EventSystem.current != null)
            UnityEngine.EventSystems.EventSystem.current.gameObject.SetActive(false);

        if (Application.CanStreamedLevelBeLoaded(settingsSceneName))
        {
            AudioSettingsService.IsOpenedFromPause = true;
            _view.HideAll();
            SceneManager.LoadScene(settingsSceneName, LoadSceneMode.Additive);
        }
        else
        {
            Debug.LogWarning($"Сцена настроек '{settingsSceneName}' ещё не создана!");
        }
    }

    private void AskExitToMenu()
    {
        _pendingAction = PendingExitAction.ToMainMenu;
        _view.ShowExitConfirmation("Выйти в главное меню?");
    }

    private void AskQuitGame()
    {
        _pendingAction = PendingExitAction.QuitGame;
        _view.ShowExitConfirmation("Выйти из игры?");
    }

    private void ReturnToMainPause()
    {
        _pendingAction = PendingExitAction.None;
        _view.ShowMainPause();
    }

    private void OpenSlotSelector()
    {
        GameSaveData[] allSlots = new GameSaveData[SaveSystemService.TotalSlots];
        Texture2D[] allScreenshots = new Texture2D[SaveSystemService.TotalSlots];

        for (int i = 0; i < SaveSystemService.TotalSlots; i++)
        {
            allSlots[i] = SaveSystemService.LoadSlotMetadata(i);
            allScreenshots[i] = allSlots[i].isEmpty ? null : SaveSystemService.LoadSlotScreenshot(i);
        }

        _view.ShowSlotSelection(allSlots, allScreenshots);
    }

    private void SaveAndExit(int slotIndex)
    {
        StartCoroutine(CaptureCleanScreenshotAndExit(slotIndex));
    }

    private IEnumerator CaptureCleanScreenshotAndExit(int slotIndex)
    {
        _view.HideAll();
        Time.timeScale = 1f;

        int actionsCount = _storyService != null ? _storyService.CurrentActionsCount : 0;
        string currentScene = SceneManager.GetActiveScene().name;

        yield return SaveSystemService.SaveToSlotWithScreenshot(
            slotIndex,
            episodeTitle,
            currentScene,
            actionsCount,
            onComplete: ExecuteExitWithoutSave
        );
    }

    private void ExecuteExitWithoutSave()
    {
        Time.timeScale = 1f;

        if (_pendingAction == PendingExitAction.ToMainMenu)
        {
            if (Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
                SceneManager.LoadScene(mainMenuSceneName);
            else
                Debug.LogWarning($"Сцена меню '{mainMenuSceneName}' не добавлена в Build Settings!");
        }
        else if (_pendingAction == PendingExitAction.QuitGame)
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
