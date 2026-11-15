using UnityEngine;
using Zenject;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour, IPlayerMovement
{
    [Header("Настройки движения")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float mouseSensitivity = 15f;
    [SerializeField] private Transform playerCameraTransform;

    private CharacterController _characterController;
    private IInputService _inputService;

    private float _verticalRotation = 0f;
    private float _verticalVelocity = 0f;

    [Inject]
    public void Construct(IInputService inputService)
    {
        _inputService = inputService;
    }

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        HandleMovement();
        HandleRotation();
    }

    private void HandleMovement()
    {
        if (_characterController.isGrounded)
        {
            _verticalVelocity = -2f;
        }
        else
        {
            _verticalVelocity += gravity * Time.deltaTime;
        }

        Vector2 moveInput = _inputService.MoveInput;
        Vector3 move = transform.forward * moveInput.y + transform.right * moveInput.x;
        Vector3 finalVelocity = move * moveSpeed;
        finalVelocity.y = _verticalVelocity;

        _characterController.Move(finalVelocity * Time.deltaTime);
    }

    private void HandleRotation()
    {
        Vector2 lookInput = _inputService.LookInput;

        float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);

        if (playerCameraTransform != null)
        {
            float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;
            _verticalRotation -= mouseY;
            _verticalRotation = Mathf.Clamp(_verticalRotation, -60f, 60f);
            playerCameraTransform.localRotation = Quaternion.Euler(_verticalRotation, 0f, 0f);
        }
    }

    public void ToggleControls(bool isEnabled)
    {
        this.enabled = isEnabled;

        if (isEnabled)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
