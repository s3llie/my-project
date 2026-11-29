using System;
using UnityEngine;

[Serializable]
public class StoryStageData
{
    [Header("Условие перехода")]
    public string stageName = "Этап 1";
    public int requiredActionsCount = 0;

    [Header("Картинка в глазке (одна из 4)")]
    public Sprite peepholeSprite;

    [Header("Новые волны, которые появятся на радио")]
    public RadioWaveData[] wavesToUnlock;

    [Header("Менять ли атмосферу?")]
    public bool advanceHorrorOnReach = false;
}

