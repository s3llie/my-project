namespace Game.Scripts.Core
{
    public interface IDialogueService
    {
        bool IsDialogueRunning { get; }
        void StartDialogue(string nodeName);
    }
}