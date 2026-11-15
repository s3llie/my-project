using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class VisualEffectsService : MonoBehaviour, IVisualEffectService
{
    [System.Serializable]
    public struct HorrorPreset
    {
        public float grainIntensity;
        public float vignetteIntensity;
        public Color colorFilter;
    }

    [Header("Настройки эффектов по часам")]
    [SerializeField] private HorrorPreset[] storySteps;
    [SerializeField] private float changeSpeed = 0.5f;

    private PostProcessVolume _volume;
    private Grain _grainLayer;
    private Vignette _vignetteLayer;
    private ColorGrading _colorGradingLayer;

    private int _currentStep = 0;
    private bool _isChanging = false; 

    private float _targetGrain;
    private float _targetVignette;
    private Color _targetColor;

    private void Awake()
    {
        _volume = GetComponent<PostProcessVolume>();

        if (_volume != null)
        {
            _volume.profile.TryGetSettings(out _grainLayer);
            _volume.profile.TryGetSettings(out _vignetteLayer);
            _volume.profile.TryGetSettings(out _colorGradingLayer);
        }

        if (storySteps.Length > 0)
        {
            _targetGrain = storySteps[0].grainIntensity;
            _targetVignette = storySteps[0].vignetteIntensity;
            _targetColor = storySteps[0].colorFilter;
            ApplyInstantSettings(0);
        }
    }

    private void Update()
    {
        // Если атмосфера сейчас не меняется — ничего не делаем
        if (!_isChanging) return;

        if (_grainLayer != null)
            _grainLayer.intensity.value = Mathf.MoveTowards(_grainLayer.intensity.value, _targetGrain, Time.deltaTime * changeSpeed);

        if (_vignetteLayer != null)
            _vignetteLayer.intensity.value = Mathf.MoveTowards(_vignetteLayer.intensity.value, _targetVignette, Time.deltaTime * changeSpeed);

        if (_colorGradingLayer != null)
            _colorGradingLayer.colorFilter.value = Color.Lerp(_colorGradingLayer.colorFilter.value, _targetColor, Time.deltaTime * changeSpeed * 2f);

        // Проверяем, дошли ли эффекты до цели
        if (Mathf.Approximately(_grainLayer.intensity.value, _targetGrain) &&
            Mathf.Approximately(_vignetteLayer.intensity.value, _targetVignette))
        {
            _isChanging = false;
        }
    }

    public void AdvanceStoryHorror()
    {
        if (_currentStep + 1 < storySteps.Length)
        {
            _currentStep++;

            _targetGrain = storySteps[_currentStep].grainIntensity;
            _targetVignette = storySteps[_currentStep].vignetteIntensity;
            _targetColor = storySteps[_currentStep].colorFilter;
            _isChanging = true; // Включаем плавный переход

            Debug.Log($"<color=cyan>Атмосфера меняется!</color> Включается Element {_currentStep}");
        }
        else
        {
            Debug.LogWarning("Сюжет дошел до финального пресета!");
        }
    }

    private void ApplyInstantSettings(int stepIndex)
    {
        if (_grainLayer != null) _grainLayer.intensity.value = storySteps[stepIndex].grainIntensity;
        if (_vignetteLayer != null) _vignetteLayer.intensity.value = storySteps[stepIndex].vignetteIntensity;
        if (_colorGradingLayer != null) _colorGradingLayer.colorFilter.value = storySteps[stepIndex].colorFilter;
    }
}
