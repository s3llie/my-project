using System.Collections;
using UnityEngine;
using Zenject;

public class PeepholeController : MonoBehaviour, IPeepholeController
{
    [Header("Настройки взаимодействия")]
    [SerializeField] private Camera playerMainCamera;
    [SerializeField] private float interactDistance = 3f;

    private IInputService _inputService;
    private IPlayerMovement _playerMovement;
    private IPeepholeView _peepholeView;
    private IVisualEffectService _fxService;

    [Inject]
    public void Construct(
        IInputService inputService,
        IPlayerMovement playerMovement,
        IPeepholeView peepholeView,
        IVisualEffectService fxService)
    {
        _inputService = inputService;
        _playerMovement = playerMovement;
        _peepholeView = peepholeView;
        _fxService = fxService;
    }

    private void OnEnable()
    {
        if (_peepholeView != null) _peepholeView.Hide();

        if (_inputService != null)
        {
            _inputService.OnInteractPressed += HandleInteractPressed;
            _inputService.OnExitPeepholePressed += ExitPeepholeMode;
        }
    }

    private void OnDisable()
    {
        if (_inputService != null)
        {
            _inputService.OnInteractPressed -= HandleInteractPressed;
            _inputService.OnExitPeepholePressed -= ExitPeepholeMode;
        }
    }

    private void HandleInteractPressed()
    {
        Ray ray = playerMainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            if (hit.collider.TryGetComponent(out IInteractable interactable))
            {
                interactable.Interact();
            }
        }
    }

    public void EnterPeepholeMode()
    {
        if (_playerMovement != null) _playerMovement.ToggleControls(false);
        if (_peepholeView != null) _peepholeView.Show();

        _inputService.EnablePeepholeMap();
    }

    public void ExitPeepholeMode()
    {
        if (_peepholeView != null) _peepholeView.Hide();
        if (_playerMovement != null) _playerMovement.ToggleControls(true);

        _inputService.EnablePlayerMap();

        StartCoroutine(LockCursorNextFrame());
        Debug.Log("Вернулись в 3D-комнату.");
    }

    private IEnumerator LockCursorNextFrame()
    {
        yield return null;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
