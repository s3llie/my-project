using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

public class MainMenuController : MonoBehaviour
{
    [Header("Названия сцен (добавь их в Build Settings)")]
    [SerializeField] private string firstEpisodeSceneName = "SampleScene";
    [SerializeField] private string episodeSelectSceneName = "EpisodeSelectScene";
    [SerializeField] private string savesSceneName = "SavesScene";
    [SerializeField] private string achievementsSceneName = "AchievementsScene";
    [SerializeField] private string settingsSceneName = "SettingsScene";

    private IMainMenuView _menuView;
    private const string HasPlayedKey = "HasPlayedBefore";

    [Inject]
    public void Construct(IMainMenuView menuView)
    {
        _menuView = menuView;
    }

    private void Start()
    {
        // Показываем курсор в главном меню
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        bool hasPlayedBefore = PlayerPrefs.GetInt(HasPlayedKey, 0) == 1;

        if (_menuView != null)
        {
            _menuView.UpdateStartButtonLabel(hasPlayedBefore);

            _menuView.OnStartOrNewGameClicked += HandleStartOrNewGame;
            _menuView.OnSavesClicked += OpenSavesScene;
            _menuView.OnAchievementsClicked += OpenAchievementsScene;
            _menuView.OnSettingsClicked += OpenSettingsScene;
            _menuView.OnExitClicked += ExitGame;
        }
    }

    private void OnDestroy()
    {
        if (_menuView != null)
        {
            _menuView.OnStartOrNewGameClicked -= HandleStartOrNewGame;
            _menuView.OnSavesClicked -= OpenSavesScene;
            _menuView.OnAchievementsClicked -= OpenAchievementsScene;
            _menuView.OnSettingsClicked -= OpenSettingsScene;
            _menuView.OnExitClicked -= ExitGame;
        }
    }

    private void HandleStartOrNewGame()
    {
        bool hasPlayedBefore = PlayerPrefs.GetInt(HasPlayedKey, 0) == 1;

        if (!hasPlayedBefore)
        {
            // Первый запуск: запоминаем, что игрок начал игру, и запускаем 1-й эпизод
            PlayerPrefs.SetInt(HasPlayedKey, 1);
            PlayerPrefs.SetInt("MaxUnlockedEpisode", 1);
            PlayerPrefs.Save();

            LoadSceneSafe(firstEpisodeSceneName);
        }
        else
        {
            // Повторный запуск: открываем сцену выбора открытых эпизодов
            LoadSceneSafe(episodeSelectSceneName);
        }
    }

    private void OpenSavesScene() => LoadSceneSafe(savesSceneName);
    private void OpenAchievementsScene() => LoadSceneSafe(achievementsSceneName);
    private void OpenSettingsScene() => LoadSceneSafe(settingsSceneName);

    private void LoadSceneSafe(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning($"Сцена '{sceneName}' ещё не создана или не добавлена в File -> Build Settings!");
        }
    }

    public void ExitGame()
    {
        Debug.Log("Выход из игры...");
        Application.Quit();

#if UNITY_EDITOR
        // Останавливает Play Mode, если тестируешь выход прямо в редакторе Unity
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
