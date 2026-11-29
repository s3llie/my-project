using System;
using System.Collections;
using System.IO;
using UnityEngine;

[Serializable]
public class GameSaveData
{
    public bool isEmpty = true;
    public string episodeTitle = "Ёпизод 1";
    public string sceneName = "Game";
    public int storyActionsCount = 0;
    public string saveTimestamp = "";
    public string screenshotFileName = "";
}

public static class SaveSystemService
{
    public const int TotalSlots = 4;
    public static int PendingLoadSlotIndex = -1;

    private static string GetSlotKey(int slotIndex) => $"SaveSlot_{slotIndex}";

    private static string GetScreenshotPath(int slotIndex) =>
        Path.Combine(Application.persistentDataPath, $"SaveSlot_{slotIndex}.jpg");

    public static GameSaveData LoadSlotMetadata(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= TotalSlots) return new GameSaveData();

        string json = PlayerPrefs.GetString(GetSlotKey(slotIndex), string.Empty);
        if (string.IsNullOrEmpty(json))
        {
            return new GameSaveData { isEmpty = true };
        }

        return JsonUtility.FromJson<GameSaveData>(json);
    }

    // «апускай через StartCoroutine(SaveSystemService.SaveToSlotWithScreenshot(...))
    public static IEnumerator SaveToSlotWithScreenshot(
        int slotIndex,
        string episodeTitle,
        string sceneName,
        int actionsCount,
        Action onComplete = null)
    {
        if (slotIndex < 0 || slotIndex >= TotalSlots) yield break;

        // ∆дЄм конца кадра, чтобы захватить чистую картинку сцены
        yield return new WaitForEndOfFrame();

        Texture2D screenTex = ScreenCapture.CaptureScreenshotAsTexture();
        if (screenTex != null)
        {
            byte[] jpgBytes = screenTex.EncodeToJPG(75);
            File.WriteAllBytes(GetScreenshotPath(slotIndex), jpgBytes);
            UnityEngine.Object.Destroy(screenTex);
        }

        GameSaveData data = new GameSaveData
        {
            isEmpty = false,
            episodeTitle = episodeTitle,
            sceneName = sceneName,
            storyActionsCount = actionsCount,
            saveTimestamp = DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
            screenshotFileName = $"SaveSlot_{slotIndex}.jpg"
        };

        PlayerPrefs.SetString(GetSlotKey(slotIndex), JsonUtility.ToJson(data));
        PlayerPrefs.Save();

        Debug.Log($"<color=green>—охранено в слот #{slotIndex + 1} ({data.saveTimestamp}) со скриншотом!</color>");
        onComplete?.Invoke();
    }

    public static Texture2D LoadSlotScreenshot(int slotIndex)
    {
        string path = GetScreenshotPath(slotIndex);
        if (!File.Exists(path)) return null;

        byte[] bytes = File.ReadAllBytes(path);
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(bytes);
        return tex;
    }

    public static void DeleteSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= TotalSlots) return;

        PlayerPrefs.DeleteKey(GetSlotKey(slotIndex));
        PlayerPrefs.Save();

        string path = GetScreenshotPath(slotIndex);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
