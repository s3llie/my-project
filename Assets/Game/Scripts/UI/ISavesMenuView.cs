using System;
using TMPro;
using UnityEngine;

public interface ISavesMenuView
{
    event Action<int> OnSlotLoadClicked;
    event Action<int> OnSlotDeleteClicked;
    event Action OnBackClicked;
    void RefreshSlots(GameSaveData[] slotsData, Texture2D[] screenshots);
}
