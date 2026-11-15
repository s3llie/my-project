using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RadioView : MonoBehaviour, IRadioView
{
    [SerializeField] private CanvasGroup radioUiCanvasGroup;
    [SerializeField] private TextMeshProUGUI frequencyText;

    private void Awake()
    {
        if (radioUiCanvasGroup != null)
            radioUiCanvasGroup.alpha = 0f;
    }

    public void SetAlpha(float alpha)
    {
        if (radioUiCanvasGroup != null)
            radioUiCanvasGroup.alpha = alpha;
    }

    public void UpdateFrequencyText(float frequency)
    {
        if (frequencyText != null)
            frequencyText.text = frequency.ToString("F1") + " MHz";
    }
}
