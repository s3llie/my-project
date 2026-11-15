using Game.Scripts.Core;
using UnityEngine;
using Zenject;

public class DialogueInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private string nodeName = "TestDialogue";

    private IDialogueService _dialogueService;

    [Inject]
    public void Construct(IDialogueService dialogueService)
    {
        _dialogueService = dialogueService;
    }

    public void Interact()
    {
        if (_dialogueService != null)
        {
            _dialogueService.StartDialogue(nodeName);
        }
    }
}