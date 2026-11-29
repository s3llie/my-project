using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
[DefaultExecutionOrder(-100)]
public class SettingsController : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    private ISettingsView _view;


    [Inject]
    public void Construct(ISettingsView view)
    {
        _view = view;
    }

    private void Awake()
    {
        if (AudioSettingsService.IsOpenedFromPause || AudioSettingsService.IsOpenedFromRadio)
        {
            var allEventSystems = FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsSortMode.None);
            if (allEventSystems.Length > 1)
            {
                foreach (var es in allEventSystems)
                {
                    if (es.gameObject.scene == gameObject.scene)
                    {
                        es.gameObject.SetActive(false);
                    }
                }
            }
        }
    }
    private void Start()
    {

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (_view != null)
        {
            _view.SyncUI(AudioSettingsService.Volume, AudioSettingsService.IsSoundEnabled);

            _view.OnVolumeChanged += HandleVolumeChanged;
            _view.OnSoundToggleChanged += HandleToggleChanged;
            _view.OnBackClicked += BackToMenu;
        }
    }

    private void OnDestroy()
    {
        if (_view != null)
        {
            _view.OnVolumeChanged -= HandleVolumeChanged;
            _view.OnSoundToggleChanged -= HandleToggleChanged;
            _view.OnBackClicked -= BackToMenu;
        }
    }

    private void HandleVolumeChanged(float newVolume)
    {
        AudioSettingsService.SetVolume(newVolume);
        _view.SyncUI(AudioSettingsService.Volume, AudioSettingsService.IsSoundEnabled);
    }

    private void HandleToggleChanged(bool isEnabled)
    {
        AudioSettingsService.SetSoundEnabled(isEnabled);
        _view.SyncUI(AudioSettingsService.Volume, AudioSettingsService.IsSoundEnabled);
    }

    private void BackToMenu()
    {
        if (AudioSettingsService.IsOpenedFromRadio && SceneManager.sceneCount > 1)
        {
            AudioSettingsService.IsOpenedFromRadio = false;

            var radioController = FindFirstObjectByType<RadioController>();
            if (radioController != null)
            {
                radioController.ReturnFromSettingsToRadio();
            }

            SceneManager.UnloadSceneAsync(gameObject.scene);
        }
        else if (AudioSettingsService.IsOpenedFromPause && SceneManager.sceneCount > 1)
        {
            AudioSettingsService.IsOpenedFromPause = false;

            var pauseController = FindFirstObjectByType<PauseMenuController>();
            if (pauseController != null)
            {
                pauseController.ResumeGame();
            }

            SceneManager.UnloadSceneAsync(gameObject.scene);
        }
        else
        {
            AudioSettingsService.IsOpenedFromPause = false;
            AudioSettingsService.IsOpenedFromRadio = false;
            Time.timeScale = 1f;

            if (Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
                SceneManager.LoadScene(mainMenuSceneName);
        }
    }



}
