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
        {
            radioUiCanvasGroup.alpha = alpha;
            bool isVisible = alpha > 0.01f;
            radioUiCanvasGroup.blocksRaycasts = isVisible;
            radioUiCanvasGroup.interactable = isVisible;
        }
    }


    public void UpdateFrequencyText(float frequency)
    {
        if (frequencyText != null)
            frequencyText.text = frequency.ToString("F1") + " MHz";
    }

}
