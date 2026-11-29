using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public interface INoteView
{
    bool IsOpen { get; }
    event Action OnCloseButtonClicked;
    void OpenNote(string title, string content);
    void CloseNote();
}

public class NoteView : MonoBehaviour, INoteView
{
    [SerializeField] private GameObject notePanel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI contentText;
    [SerializeField] private Button closeButton; 

    public bool IsOpen { get; private set; }
    public event Action OnCloseButtonClicked;

    private void Awake()
    {
        if (notePanel != null)
            notePanel.SetActive(false);

        if (closeButton != null)
            closeButton.onClick.AddListener(() => OnCloseButtonClicked?.Invoke());
    }

    public void OpenNote(string title, string content)
    {
        IsOpen = true;
        if (titleText != null) titleText.text = title;
        if (contentText != null) contentText.text = content;
        if (notePanel != null) notePanel.SetActive(true);
    }

    public void CloseNote()
    {
        IsOpen = false;
        if (notePanel != null) notePanel.SetActive(false);
    }
}
