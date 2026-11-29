using System;
using UnityEngine;

public interface IPauseMenuView
{
    bool IsOpen { get; }

    event Action OnResumeClicked;
    event Action OnSettingsClicked;
    event Action OnExitToMenuClicked;
    event Action OnExitGameClicked;

    event Action OnConfirmSaveClicked;
    event Action OnConfirmWithoutSaveClicked;
    event Action OnCancelConfirmClicked;

    event Action<int> OnSaveToSlotClicked;
    event Action OnCancelSlotSelectClicked;

    void ShowMainPause();
    void ShowExitConfirmation(string titleText);
    void ShowSlotSelection(GameSaveData[] slotsData, Texture2D[] screenshots);
    void HideAll();
}
