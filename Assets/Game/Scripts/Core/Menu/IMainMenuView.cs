using System;

public interface IMainMenuView
{
    event Action OnStartOrNewGameClicked;
    event Action OnSavesClicked;
    event Action OnAchievementsClicked;
    event Action OnSettingsClicked;
    event Action OnExitClicked;

    void UpdateStartButtonLabel(bool hasPlayedBefore);
}
