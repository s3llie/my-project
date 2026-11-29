using System;
using UnityEngine;
[Serializable]
public class RadioWaveData
{
    public string waveName = "Волна";
    public float frequency = 84.0f;
    public AudioClip clip;
    [Tooltip("Если true — волна играет всегда (как вальс). Если false — сработает один раз как сюжетная.")]
    public bool isLoopingMusic = true;
    [HideInInspector] public bool hasTriggered = false;
}
public interface IRadioController
{
    void AddOrUpdateWave(RadioWaveData newWave);
    void UnlockWaltzWave();
}