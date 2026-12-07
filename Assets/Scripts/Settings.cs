using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "Settings", menuName = "Settings")]
public class Settings : ScriptableObject
{
    [SerializeField] private AudioMixer Mixer;
    [SerializeField] private float FOV = 90;

    private float MasterValue;
    private float SFXValue;

    public void SetFOV(float value)
    {
        FOV = value;
    }

    public float GetFOVValue()
    {
        return FOV;
    }

    public void SetMasterVolume(float value)
    {
        MasterValue = value;
        Mixer.SetFloat("Master", Mathf.Log10(value) * 20f);
    }

    public float GetMasterVolume()
    {
        return MasterValue;
    }

    public void SetSFXVolume(float value)
    {
        SFXValue = value;
        Mixer.SetFloat("SFX", Mathf.Log10(value) * 20f);
    }

    public float GetSFXVolume()
    {
        return SFXValue;
    }
}
