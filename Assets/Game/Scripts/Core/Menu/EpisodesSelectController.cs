using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

public class EpisodeSelectController : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    private IEpisodeSelectView _view;
    private const string MaxEpisodeKey = "MaxUnlockedEpisode";

    [Inject]
    public void Construct(IEpisodeSelectView view)
    {
        _view = view;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        int maxUnlocked = PlayerPrefs.GetInt(MaxEpisodeKey, 1);

        if (_view != null)
        {
            _view.SetupEpisodes(maxUnlocked);
            _view.OnEpisodeSelected += LoadEpisode;
            _view.OnBackClicked += BackToMenu;
        }
    }

    private void OnDestroy()
    {
        if (_view != null)
        {
            _view.OnEpisodeSelected -= LoadEpisode;
            _view.OnBackClicked -= BackToMenu;
        }
    }

    private void LoadEpisode(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName))
            SceneManager.LoadScene(sceneName);
        else
            Debug.LogWarning($"Сцена эпизода '{sceneName}' не добавлена в Build Settings!");
    }

    private void BackToMenu()
    {
        if (Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
            SceneManager.LoadScene(mainMenuSceneName);
    }
}
