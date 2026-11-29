using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPeepholeView 
{
    void Show();
    void Hide();
    void SetPeepholeImage(Sprite newSprite);
}
