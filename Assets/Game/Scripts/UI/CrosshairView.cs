using UnityEngine;
using TMPro;

public interface ICrosshairView
{
    void SetInteractState(bool canInteract);
    void SetVisible(bool isVisible);
}

public class CrosshairView : MonoBehaviour, ICrosshairView
{
    [SerializeField] private TextMeshProUGUI crosshairText;

    [Header("Символы и размер")]
    [SerializeField] private string normalSymbol = "•";
    [SerializeField] private string interactSymbol = "[E]";
    [SerializeField] private float normalFontSize = 28f;
    [SerializeField] private float interactFontSize = 24f;

    private void Awake()
    {
        SetInteractState(false);
    }

    public void SetInteractState(bool canInteract)
    {
        if (crosshairText == null) return;

        crosshairText.text = canInteract ? interactSymbol : normalSymbol;
        crosshairText.fontSize = canInteract ? interactFontSize : normalFontSize;
    }

    public void SetVisible(bool isVisible)
    {
        gameObject.SetActive(isVisible);
    }
}
