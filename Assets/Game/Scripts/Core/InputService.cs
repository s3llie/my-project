using System;
using UnityEngine;
using Zenject;

public class InputService : IInputService, IDisposable
{
    public Vector2 MoveInput => _controls.Player.Move.ReadValue<Vector2>();
    public Vector2 LookInput => _controls.Player.Look.ReadValue<Vector2>();
    public float RadioTuneInput => _controls.Radio.Tune.ReadValue<float>();


    public event Action OnInteractPressed;
    public event Action OnExitPeepholePressed;
    public event Action OnExitRadioPressed;

    private readonly Controls _controls;

    public InputService()
    {
        _controls = new Controls();

        _controls.Player.Interact.performed += ctx => OnInteractPressed?.Invoke();
        _controls.Peephole.Exit.performed += ctx => OnExitPeepholePressed?.Invoke();
        _controls.Radio.ExitRadio.performed += ctx => OnExitRadioPressed?.Invoke();

        EnablePlayerMap();
    }

    public void Dispose()
    {
        _controls.Disable();
        _controls.Dispose();
    }

    public void EnablePlayerMap()
    {
        _controls.Peephole.Disable();
        _controls.Radio.Disable();
        _controls.Player.Enable();
    }

    public void EnablePeepholeMap()
    {
        _controls.Player.Disable();
        _controls.Radio.Disable();
        _controls.Peephole.Enable();
    }

    public void EnableRadioMap()
    {
        _controls.Player.Disable();
        _controls.Peephole.Disable();
        _controls.Radio.Enable();
    }
}
