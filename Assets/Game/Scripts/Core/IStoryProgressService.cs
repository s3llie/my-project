public interface IStoryProgressService
{
    int CurrentActionsCount { get; }
    void RegisterStoryAction();
    void SetStageByIndex(int stageIndex);
    void RestoreActionsCount(int savedActions);
}
