using UnityEngine;
using Zenject;

public class StoryProgressService : MonoBehaviour, IStoryProgressService
{
    [Header("Список сюжетных этапов по порядку")]
    [SerializeField] private StoryStageData[] stages;

    public int CurrentActionsCount { get; private set; } = 0;
    private int _currentStageIndex = -1;

    private IRadioController _radioController;
    private IPeepholeView _peepholeView;
    private IVisualEffectService _fxService;
    private IPeepholeController _peepholeController;

    [Inject]
    public void Construct(
        IRadioController radioController,
        IPeepholeView peepholeView,
        IVisualEffectService fxService,
        IPeepholeController peepholeController)
    {
        _radioController = radioController;
        _peepholeView = peepholeView;
        _fxService = fxService;
        _peepholeController = peepholeController;
    }

    private void Start()
    {
        if (SaveSystemService.PendingLoadSlotIndex >= 0)
        {
            GameSaveData data = SaveSystemService.LoadSlotMetadata(SaveSystemService.PendingLoadSlotIndex);
            SaveSystemService.PendingLoadSlotIndex = -1;

            if (!data.isEmpty)
            {
                RestoreActionsCount(data.storyActionsCount);
                return;
            }
        }

        CheckStagesProgress();
    }

    public void RestoreActionsCount(int savedActions)
    {
        CurrentActionsCount = savedActions;
        CheckStagesProgress();
    }

    public void RegisterStoryAction()
    {
        CurrentActionsCount++;
        Debug.Log($"<color=cyan>Сюжетное действие #{CurrentActionsCount}</color>");
        CheckStagesProgress();
    }

    private void CheckStagesProgress()
    {
        if (stages == null || stages.Length == 0) return;

        for (int i = _currentStageIndex + 1; i < stages.Length; i++)
        {
            if (CurrentActionsCount >= stages[i].requiredActionsCount)
            {
                ApplyStage(i);
            }
        }
    }

    public void SetStageByIndex(int stageIndex)
    {
        if (stages == null || stageIndex < 0 || stageIndex >= stages.Length) return;
        ApplyStage(stageIndex);
    }

    private void ApplyStage(int index)
    {
        _currentStageIndex = index;
        StoryStageData stage = stages[index];

        Debug.Log($"<color=yellow>Наступил сюжетный этап: {stage.stageName}</color>");

        if (_radioController != null && stage.wavesToUnlock != null)
        {
            foreach (var wave in stage.wavesToUnlock)
            {
                _radioController.AddOrUpdateWave(wave);
            }
        }

        if (_peepholeView != null && stage.peepholeSprite != null)
        {
            _peepholeView.SetPeepholeImage(stage.peepholeSprite);
            if (_peepholeController != null)
            {
                _peepholeController.OnPeepholeImageUpdated();
            }
        }

        if (stage.advanceHorrorOnReach && _fxService != null)
        {
            _fxService.AdvanceStoryHorror();
        }
    }
}
