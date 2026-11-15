using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IInputService
{
    Vector2 MoveInput {  get; }
    Vector2 LookInput { get; }
    float RadioTuneInput { get; }

    event Action OnInteractPressed;
    event Action OnExitPeepholePressed;
    event Action OnExitRadioPressed;

    void EnablePlayerMap();
    void EnablePeepholeMap();
    void EnableRadioMap();

}
