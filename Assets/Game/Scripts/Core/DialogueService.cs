using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Yarn.Unity;
using Zenject;

public interface IDialogueService
{
bool IsDialogueRunning { get; }
void StartDialogue(string nodeName);
}

public class DialogueService : MonoBehaviour, IDialogueService
{
[SerializeField] private DialogueRunner dialogueRunner;
[SerializeField] private Transform optionsContainer; // Перетащи сюда Options Presenter

public bool IsDialogueRunning => dialogueRunner != null && dialogueRunner.IsDialogueRunning;

private IVisualEffectService _fxService;
private IPlayerMovement _playerMovement;
private int _selectedOptionIndex = 0;

[Inject]
public void Construct(IPlayerMovement playerMovement, IVisualEffectService fxService)
{
    _playerMovement = playerMovement;
    _fxService = fxService;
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

    // Ищем все активные кнопки вариантов ответа на экране
    Button[] optionButtons = optionsContainer != null
        ? optionsContainer.GetComponentsInChildren<Button>(false)
        : new Button[0];

    // Если сейчас на экране есть кнопки выбора вариантов
    if (optionButtons.Length > 0)
    {
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            _selectedOptionIndex--;
            if (_selectedOptionIndex < 0) _selectedOptionIndex = optionButtons.Length - 1;
        }
        else if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            _selectedOptionIndex++;
            if (_selectedOptionIndex >= optionButtons.Length) _selectedOptionIndex = 0;
        }

        // Подсвечиваем выбранную кнопку
        _selectedOptionIndex = Mathf.Clamp(_selectedOptionIndex, 0, optionButtons.Length - 1);
        optionButtons[_selectedOptionIndex].Select();

        // Нажимаем выбранную кнопку на F
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            optionButtons[_selectedOptionIndex].onClick.Invoke();
            _selectedOptionIndex = 0;
        }
        return;
    }

    // Если кнопок выбора нет — просто листаем обычную фразу на F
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
}

private void OnDialogueFinished()
{
    if (_playerMovement != null)
        _playerMovement.ToggleControls(true);
}

[YarnCommand("advance_horror")]
public void AdvanceHorrorCommand()
{
    if(_fxService != null)
        _fxService.AdvanceStoryHorror();
}

}