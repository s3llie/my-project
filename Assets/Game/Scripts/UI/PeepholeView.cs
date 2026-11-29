using UnityEngine;
using UnityEngine.UI;

public class PeepholeView : MonoBehaviour, IPeepholeView
{
    [SerializeField] private GameObject peepholeCanvas; 
    [SerializeField] private Image peepholeImage;
    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
    public void SetPeepholeImage(Sprite newSprite)
    {
        if (peepholeImage != null && newSprite != null)
        {
            peepholeImage.sprite = newSprite;
        }
    }
}