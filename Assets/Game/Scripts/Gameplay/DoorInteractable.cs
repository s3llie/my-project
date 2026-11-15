using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class DoorInteractable : MonoBehaviour, IInteractable
{
    private IPeepholeController _peepholeController;

    [Inject]
    public void Construct(IPeepholeController peepholeController)
    {
        _peepholeController = peepholeController;
    }

    public void Interact()
    {
        _peepholeController.EnterPeepholeMode();
    }
}
