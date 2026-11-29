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
    private ICrosshairView _crosshairView;
    private IVisualEffectService _fxService;

    private bool _isInPeephole = false;
    private IStoryProgressService _storyService;
    private bool _hasLookedAtCurrentImage = false;

    [Inject]
    public void Construct(
        IInputService inputService,
        IPlayerMovement playerMovement,
        IPeepholeView peepholeView,
        ICrosshairView crosshairView,
        IVisualEffectService fxService,
        IStoryProgressService storyService) 
    {
        _inputService = inputService;
        _playerMovement = playerMovement;
        _peepholeView = peepholeView;
        _crosshairView = crosshairView;
        _fxService = fxService;
        _storyService = storyService;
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

    private void Update()
    {
        if (_isInPeephole || _crosshairView == null) return;

        Ray ray = playerMainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        bool isLookingAtInteractable = Physics.Raycast(ray, out RaycastHit hit, interactDistance)
                                       && hit.collider.TryGetComponent(out IInteractable _);

        _crosshairView.SetInteractState(isLookingAtInteractable);
    }

    private void HandleInteractPressed()
    {
        if (_isInPeephole) return;

        Ray ray = playerMainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            if (hit.collider.TryGetComponent(out IInteractable interactable))
            {
                interactable.Interact();
            }
        }
    }

    public void OnPeepholeImageUpdated()
    {
        _hasLookedAtCurrentImage = false;
    }

    public void EnterPeepholeMode()
    {
        _isInPeephole = true;

        if (_playerMovement != null) _playerMovement.ToggleControls(false);
        if (_peepholeView != null) _peepholeView.Show();
        if (_crosshairView != null) _crosshairView.SetVisible(false);

        if (!_hasLookedAtCurrentImage)
        {
            _hasLookedAtCurrentImage = true;
            if (_storyService != null)
            {
                _storyService.RegisterStoryAction();
            }
        }

        _inputService.EnablePeepholeMap();
    }

    public void ExitPeepholeMode()
    {
        _isInPeephole = false;

        if (_peepholeView != null) _peepholeView.Hide();
        if (_crosshairView != null) _crosshairView.SetVisible(true);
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
