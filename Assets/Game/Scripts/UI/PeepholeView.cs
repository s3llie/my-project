using UnityEngine;

public class PeepholeView : MonoBehaviour, IPeepholeView
{
    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}