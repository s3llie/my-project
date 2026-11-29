using Game.Scripts.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Yarn.Unity;
using Zenject;


public class DialogueService : MonoBehaviour, IDialogueService
{
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private Transform optionsContainer; 


    public bool IsDialogueRunning => dialogueRunner != null && dialogueRunner.IsDialogueRunning;

    private IPlayerMovement _playerMovement;
    private int _selectedOptionIndex = 0;
    private IVisualEffectService _fxService;
    private IStoryProgressService _storyService;

    [Inject]
    public void Construct(
        IPlayerMovement playerMovement,
        IVisualEffectService fxService,
        IStoryProgressService storyService)
    {
        _playerMovement = playerMovement;
        _fxService = fxService;
        _storyService = storyService;
    }


    private void OnEnable()
    {
        if (dialogueRunner != null)
        {
            dialogueRunner.onDialogueStart.AddListener(OnDialogueStarted);
            dialogueRunner.onDialogueComplete.AddListener(OnDialogueFinished);
        }
    }

    private void OnDisable()
    {
        if (dialogueRunner != null)
        {
            dialogueRunner.onDialogueStart.RemoveListener(OnDialogueStarted);
            dialogueRunner.onDialogueComplete.RemoveListener(OnDialogueFinished);
        }
    }

    private void Update()
    {
        if (!IsDialogueRunning || Keyboard.current == null) return;

        Selectable[] optionItems = optionsContainer != null
            ? optionsContainer.GetComponentsInChildren<Selectable>(false)
            : System.Array.Empty<Selectable>();

        if (optionItems.Length > 0)
        {
            if (Keyboard.current.wKey.wasPressedThisFrame)
            {
                _selectedOptionIndex--;
                if (_selectedOptionIndex < 0) _selectedOptionIndex = optionItems.Length - 1;
            }
            else if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                _selectedOptionIndex++;
                if (_selectedOptionIndex >= optionItems.Length) _selectedOptionIndex = 0;
            }

            _selectedOptionIndex = Mathf.Clamp(_selectedOptionIndex, 0, optionItems.Length - 1);

            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(optionItems[_selectedOptionIndex].gameObject);
            }

            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                GameObject targetOption = optionItems[_selectedOptionIndex].gameObject;
                _selectedOptionIndex = 0;

                ExecuteEvents.Execute(
                    targetOption,
                    new PointerEventData(EventSystem.current),
                    ExecuteEvents.pointerClickHandler
                );
            }
            return;
        }

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            dialogueRunner.RequestNextLine();
        }
    }

    public void StartDialogue(string nodeName)
    {
        if (dialogueRunner == null || dialogueRunner.IsDialogueRunning) return;
        _selectedOptionIndex = 0;
        dialogueRunner.StartDialogue(nodeName);
    }

    private void OnDialogueStarted()
    {
        if (_playerMovement != null)
            _playerMovement.ToggleControls(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDialogueFinished()
    {
        if (_playerMovement != null)
            _playerMovement.ToggleControls(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    [YarnCommand("story_action")]
    public void RegisterStoryActionCommand()
    {
        if (_storyService != null)
        {
            _storyService.RegisterStoryAction();
        }
    }

    [YarnCommand("advance_horror")]
    public void AdvanceHorrorCommand()
    {
        if (_fxService != null)
        {
            _fxService.AdvanceStoryHorror();
        }
    }
}
