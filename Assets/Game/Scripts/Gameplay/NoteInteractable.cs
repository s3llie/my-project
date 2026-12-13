using UnityEngine;
using Zenject;

public class NoteInteractable : MonoBehaviour, IInteractable
{
    [Header("Содержимое записки")]
    [SerializeField] private string noteTitle = "Записка";
    [TextArea(5, 12)]
    [SerializeField] private string noteContent = "Текст записки...";

    private INoteView _noteView;
    private IPlayerMovement _playerMovement;
    private ICrosshairView _crosshairView;

    [Inject]
    public void Construct(
        INoteView noteView,
        IPlayerMovement playerMovement,
        ICrosshairView crosshairView) 
    {
        _noteView = noteView;
        _playerMovement = playerMovement;
        _crosshairView = crosshairView;
    }

    public void Interact()
    {
        if (_noteView == null || _noteView.IsOpen) return;

        if (_playerMovement != null)
            _playerMovement.ToggleControls(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (_crosshairView != null)
            _crosshairView.SetVisible(false);

        _noteView.OnCloseButtonClicked += CloseNote;
        _noteView.OpenNote(noteTitle, noteContent);
    }
    private void CloseNote()
    {
        _noteView.OnCloseButtonClicked -= CloseNote;
        _noteView.CloseNote();

        if (_crosshairView != null)
            _crosshairView.SetVisible(true); 

        if (_playerMovement != null)
            _playerMovement.ToggleControls(true);
    }
}
