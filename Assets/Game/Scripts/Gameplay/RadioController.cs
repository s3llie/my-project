using System.Collections;
using UnityEngine;
using Zenject;

public class RadioController : MonoBehaviour, IInteractable
{
    [Header("Аудио Источники")]
    [SerializeField] private AudioSource staticNoiseSource;
    [SerializeField] private AudioSource storyVoiceSource;

    [Header("Настройки Частоты")]
    [SerializeField] private float targetFrequency = 91.5f;
    [SerializeField] private float frequencyRange = 4.0f;
    [SerializeField] private float tuneSpeed = 4f;

    [Header("Камера (Zoom)")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float normalFOV = 60f;
    [SerializeField] private float zoomFOV = 35f;
    [SerializeField] private float zoomDuration = 0.5f;

    private IInputService _inputService;
    private IPlayerMovement _playerMovement;
    private IVisualEffectService _fxService;
    private IRadioView _radioView;

    private float _currentFrequency = 85.0f;
    private bool _isInteracting = false;
    private bool _hasTriggeredStory = false;

    private float _targetVoiceVolume = 0f;
    private float _targetStaticVolume = 1f;
    private Coroutine _zoomCoroutine;

    [Inject]
    public void Construct(
        IInputService inputService,
        IVisualEffectService fxService,
        IPlayerMovement playerMovement,
        IRadioView radioView)
    {
        _inputService = inputService;
        _fxService = fxService;
        _playerMovement = playerMovement;
        _radioView = radioView;
    }

    private void OnEnable()
    {
        if (_inputService != null)
            _inputService.OnExitRadioPressed += ExitRadioMode;
    }

    private void OnDisable()
    {
        if (_inputService != null)
            _inputService.OnExitRadioPressed -= ExitRadioMode;
    }

    private void Update()
    {
        if (!_isInteracting) return;

        float tuneInput = _inputService.RadioTuneInput;
        _currentFrequency += tuneInput * tuneSpeed * Time.deltaTime;
        _currentFrequency = Mathf.Clamp(_currentFrequency, 80f, 100f);

        if (_radioView != null)
            _radioView.UpdateFrequencyText(_currentFrequency);

        UpdateRadioAudioLogic();
    }

    private void UpdateRadioAudioLogic()
    {
        float distance = Mathf.Abs(_currentFrequency - targetFrequency);

        if (distance < frequencyRange)
        {
            float proximity = 1f - (distance / frequencyRange);

            _targetVoiceVolume = proximity;
            _targetStaticVolume = 1f - proximity;

            if (proximity > 0.92f)
            {
                _hasTriggeredStory = true;
            }
        }
        else
        {
            _targetVoiceVolume = 0f;
            _targetStaticVolume = 1f;
        }

        storyVoiceSource.volume = Mathf.MoveTowards(storyVoiceSource.volume, _targetVoiceVolume, Time.deltaTime * 2f);
        staticNoiseSource.volume = Mathf.MoveTowards(staticNoiseSource.volume, _targetStaticVolume, Time.deltaTime * 2f);
    }

    // Метод интерфейса IInteractable — вызывается при взаимодействии с радио
    public void Interact()
    {
        if (_isInteracting) return;

        _isInteracting = true;
        if (_playerMovement != null) _playerMovement.ToggleControls(false);

        _inputService.EnableRadioMap();

        staticNoiseSource.volume = 1f;
        storyVoiceSource.volume = 0f;
        staticNoiseSource.Play();
        storyVoiceSource.Play();

        if (_zoomCoroutine != null) StopCoroutine(_zoomCoroutine);
        _zoomCoroutine = StartCoroutine(TransitionRadioMode(true));
    }

    private void ExitRadioMode()
    {
        if (!_isInteracting) return;

        _isInteracting = false;
        _inputService.EnablePlayerMap();

        staticNoiseSource.Stop();
        storyVoiceSource.Stop();

        if (_hasTriggeredStory)
        {
            Debug.Log("<color=red>Игрок отошел от радио. Мир начинает меняться...</color>");
            if (_fxService != null)
            {
                _fxService.AdvanceStoryHorror();
            }
            // Чтобы событие не срабатывало повторно при следующем подходе к радио
            _hasTriggeredStory = false;
        }

        if (_playerMovement != null) _playerMovement.ToggleControls(true);

        if (_zoomCoroutine != null) StopCoroutine(_zoomCoroutine);
        _zoomCoroutine = StartCoroutine(TransitionRadioMode(false));
    }

    private IEnumerator TransitionRadioMode(bool entering)
    {
        float elapsed = 0f;
        float startFOV = playerCamera != null ? playerCamera.fieldOfView : normalFOV;
        float targetFOV = entering ? zoomFOV : normalFOV;

        float startAlpha = entering ? 0f : 1f;
        float targetAlpha = entering ? 1f : 0f;

        while (elapsed < zoomDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / zoomDuration;
            float easeT = Mathf.SmoothStep(0f, 1f, t);

            if (playerCamera != null)
                playerCamera.fieldOfView = Mathf.Lerp(startFOV, targetFOV, easeT);

            if (_radioView != null)
                _radioView.SetAlpha(Mathf.Lerp(startAlpha, targetAlpha, easeT));

            yield return null;
        }

        if (playerCamera != null) playerCamera.fieldOfView = targetFOV;
        if (_radioView != null) _radioView.SetAlpha(targetAlpha);
    }
}
