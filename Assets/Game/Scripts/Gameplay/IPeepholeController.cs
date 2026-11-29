using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPeepholeController
{
    void EnterPeepholeMode();
    void ExitPeepholeMode();
    void OnPeepholeImageUpdated();
}
