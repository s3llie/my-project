using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;


public class RadioController : MonoBehaviour, IInteractable, IRadioController
{
    [Header("Аудиоисточники")]
    [SerializeField] private AudioSource staticNoiseSource; 
    [SerializeField] private AudioSource waveAudioSource;  

    [Header("Настройки частот")]
    [SerializeField] private float minFrequency = 80.0f;
    [SerializeField] private float maxFrequency = 108.0f;
    [SerializeField] private float currentFrequency = 88.0f;
    [SerializeField] private float tuneSpeed = 5f;
    [Tooltip("Ширина зоны, в которой волна начинает пробиваться сквозь помехи")]
    [SerializeField] private float frequencyTolerance = 1.2f;

    [Header("Волна с вальсом (открывается после ввода 1784)")]
    [SerializeField] private string waltzUnlockCode = "1784";
    [SerializeField] private float waltzFrequency = 84.0f;
    [SerializeField] private AudioClip waltzClip;
    private bool _isWaltzUnlocked = false;
    private string _typedCodeBuffer = "";

    [Header("Активные волны в эфире")]
    [SerializeField] private List<RadioWaveData> activeWaves = new List<RadioWaveData>();

    [Header("Настройки приближения камеры")]
    [SerializeField] private Transform radioFocusPoint;
    [SerializeField] private float cameraMoveSpeed = 5f;

    private IInputService _inputService;
    private IPlayerMovement _playerMovement;
    private IRadioView _radioView;
    private ICrosshairView _crosshairView;
    private IStoryProgressService _storyService;
    private bool _isPausedBySettings = false;

    private bool _isInRadioMode = false;
    private Camera _mainCamera;
    private Vector3 _originalCamPos;
    private Quaternion _originalCamRot;
    private RadioWaveData _currentPlayingWave;

    [Inject]
    public void Construct(
        IInputService inputService,
        IPlayerMovement playerMovement,
        IRadioView radioView,
        ICrosshairView crosshairView,
        IStoryProgressService storyService)
    {
        _inputService = inputService;
        _playerMovement = playerMovement;
        _radioView = radioView;
        _crosshairView = crosshairView;
        _storyService = storyService;
    }

    private void Awake()
    {
        activeWaves.Clear();
        _isWaltzUnlocked = false;
    }

    private void Start()
    {
        _mainCamera = Camera.main;
        if (_radioView != null)
        {
            _radioView.SetAlpha(0f);
            _radioView.UpdateFrequencyText(currentFrequency);
        }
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

    public void UnlockWaltzWave()
    {
        if (_isWaltzUnlocked) return;
        _isWaltzUnlocked = true;

        RadioWaveData waltzWave = new RadioWaveData
        {
            waveName = "Olim in Decembri",
            frequency = waltzFrequency,
            clip = waltzClip,
            isLoopingMusic = true
        };

        AddOrUpdateWave(waltzWave);
        Debug.Log("<color=green>Код 1784 принят! Волна 84.0 (вальс) разблокирована навсегда!</color>");
    }

    public void AddOrUpdateWave(RadioWaveData newWave)
    {
        if (newWave == null || newWave.clip == null) return;

        for (int i = 0; i < activeWaves.Count; i++)
        {
            if (Mathf.Approximately(activeWaves[i].frequency, newWave.frequency))
            {
                activeWaves[i].clip = newWave.clip;
                activeWaves[i].waveName = newWave.waveName;
                activeWaves[i].isLoopingMusic = newWave.isLoopingMusic;
                activeWaves[i].hasTriggered = false;
                return;
            }
        }

        activeWaves.Add(new RadioWaveData
        {
            waveName = newWave.waveName,
            frequency = newWave.frequency,
            clip = newWave.clip,
            isLoopingMusic = newWave.isLoopingMusic,
            hasTriggered = false
        });
    }

    public void Interact()
    {
        if (_isInRadioMode) return;

        _isInRadioMode = true;
        _typedCodeBuffer = "";

        if (_playerMovement != null) _playerMovement.ToggleControls(false);
        if (_crosshairView != null) _crosshairView.SetVisible(false);

        if (_mainCamera != null)
        {
            _originalCamPos = _mainCamera.transform.position;
            _originalCamRot = _mainCamera.transform.rotation;
        }

        if (_radioView != null) _radioView.SetAlpha(1f);
        if (staticNoiseSource != null && !staticNoiseSource.isPlaying) staticNoiseSource.Play();

        _inputService.EnableRadioMap();
    }

    private void ExitRadioMode()
    {
        if (!_isInRadioMode || _isPausedBySettings) return;

        _isInRadioMode = false;
        if (_radioView != null) _radioView.SetAlpha(0f);
        if (_crosshairView != null) _crosshairView.SetVisible(true);

        if (staticNoiseSource != null) staticNoiseSource.Stop();
        if (waveAudioSource != null)
        {
            waveAudioSource.Stop();
            waveAudioSource.time = 0f;
        }
        _currentPlayingWave = null;

        if (_mainCamera != null)
        {
            _mainCamera.transform.position = _originalCamPos;
            _mainCamera.transform.rotation = _originalCamRot;
        }

        _inputService.EnablePlayerMap();
        if (_playerMovement != null) _playerMovement.ToggleControls(true);
    }

    private void Update()
    {
        if (!_isInRadioMode || _isPausedBySettings) return;

        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            OpenSettingsFromRadio();
            return;
        }

        HandleCameraZoom();
        HandleFrequencyTuning();
        HandleCodeInput();
        UpdateWavesAudio();
    }

    private void HandleCameraZoom()
    {
        if (_mainCamera != null && radioFocusPoint != null)
        {
            _mainCamera.transform.position = Vector3.Lerp(_mainCamera.transform.position, radioFocusPoint.position, Time.deltaTime * cameraMoveSpeed);
            _mainCamera.transform.rotation = Quaternion.Slerp(_mainCamera.transform.rotation, radioFocusPoint.rotation, Time.deltaTime * cameraMoveSpeed);
        }
    }

    private void HandleFrequencyTuning()
    {
        float tuneInput = _inputService.TuneAxis;
        if (Mathf.Abs(tuneInput) > 0.01f)
        {
            currentFrequency += tuneInput * tuneSpeed * Time.deltaTime;
            currentFrequency = Mathf.Clamp(currentFrequency, minFrequency, maxFrequency);

            if (_radioView != null)
                _radioView.UpdateFrequencyText(currentFrequency);
        }
    }

    private void HandleCodeInput()
    {
        if (_isWaltzUnlocked || Keyboard.current == null) return;

        var kb = Keyboard.current;
        char pressedDigit = '\0';

        if (kb.digit0Key.wasPressedThisFrame || kb.numpad0Key.wasPressedThisFrame) pressedDigit = '0';
        else if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) pressedDigit = '1';
        else if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) pressedDigit = '2';
        else if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame) pressedDigit = '3';
        else if (kb.digit4Key.wasPressedThisFrame || kb.numpad4Key.wasPressedThisFrame) pressedDigit = '4';
        else if (kb.digit5Key.wasPressedThisFrame || kb.numpad5Key.wasPressedThisFrame) pressedDigit = '5';
        else if (kb.digit6Key.wasPressedThisFrame || kb.numpad6Key.wasPressedThisFrame) pressedDigit = '6';
        else if (kb.digit7Key.wasPressedThisFrame || kb.numpad7Key.wasPressedThisFrame) pressedDigit = '7';
        else if (kb.digit8Key.wasPressedThisFrame || kb.numpad8Key.wasPressedThisFrame) pressedDigit = '8';
        else if (kb.digit9Key.wasPressedThisFrame || kb.numpad9Key.wasPressedThisFrame) pressedDigit = '9';

        if (pressedDigit != '\0')
        {
            _typedCodeBuffer += pressedDigit;

            if (_typedCodeBuffer.Length > waltzUnlockCode.Length)
            {
                _typedCodeBuffer = _typedCodeBuffer.Substring(_typedCodeBuffer.Length - waltzUnlockCode.Length);
            }

            if (_typedCodeBuffer == waltzUnlockCode)
            {
                UnlockWaltzWave();
                _typedCodeBuffer = "";
            }
        }
    }

    private void UpdateWavesAudio()
    {
        RadioWaveData closestWave = null;
        float closestDistance = float.MaxValue;

        foreach (var wave in activeWaves)
        {
            float dist = Mathf.Abs(currentFrequency - wave.frequency);
            if (dist <= frequencyTolerance && dist < closestDistance)
            {
                closestDistance = dist;
                closestWave = wave;
            }
        }

        if (_currentPlayingWave != closestWave)
        {
            if (waveAudioSource != null && waveAudioSource.isPlaying)
            {
                waveAudioSource.Stop();
                waveAudioSource.time = 0f;
            }

            _currentPlayingWave = closestWave;

            if (_currentPlayingWave != null && waveAudioSource != null)
            {
                waveAudioSource.clip = _currentPlayingWave.clip;
                waveAudioSource.loop = _currentPlayingWave.isLoopingMusic;
                waveAudioSource.time = 0f;
                waveAudioSource.Play();

if (!_currentPlayingWave.isLoopingMusic && !_currentPlayingWave.hasTriggered)
                {
                    _currentPlayingWave.hasTriggered = true;
                    if (_storyService != null) _storyService.RegisterStoryAction();
                }
            }
        }
        if (_currentPlayingWave != null && waveAudioSource != null)
        {
            float linearStrength = 1f - (closestDistance / frequencyTolerance);
            float fastFadeStrength = linearStrength * linearStrength; 
            waveAudioSource.volume = fastFadeStrength;
            if (staticNoiseSource != null) staticNoiseSource.volume = 1f - fastFadeStrength;
        }
        else
        {
            if (staticNoiseSource != null) staticNoiseSource.volume = 1f;
        }
    }

    public void OpenSettingsFromRadio()
    {
        if (_isPausedBySettings) return;

        if (Application.CanStreamedLevelBeLoaded("SettingsScene"))
        {
            _isPausedBySettings = true;
            AudioSettingsService.IsOpenedFromRadio = true;

            if (_radioView != null) _radioView.SetAlpha(0f);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            UnityEngine.SceneManagement.SceneManager.LoadScene("SettingsScene", UnityEngine.SceneManagement.LoadSceneMode.Additive);
        }
    }

    public void ReturnFromSettingsToRadio()
    {
        _isPausedBySettings = false;
        if (_radioView != null) _radioView.SetAlpha(1f);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

}