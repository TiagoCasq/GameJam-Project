using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class SettingsUIBehaviour : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI fovDisplay;
    [SerializeField] private TextMeshProUGUI MasterVolumeDisplay;
    [SerializeField] private TextMeshProUGUI SFXVolumeDisplay;
    [SerializeField] private Settings settings;
    [SerializeField] private Canvas pauseUI;

    private Canvas settingsUI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        settingsUI = GetComponent<Canvas>();

        // Mudar os valores dos textos on-screen
        FOVDisplayChange();
        MasterDisplayChange();
        SFXDisplayChange();

        // Mudar os valores in-game
        settings.SetFOV(settings.GetFOVValue());
        settings.SetMasterVolume(settings.GetMasterVolume());
        settings.SetSFXVolume(settings.GetSFXVolume());
    }

    public void FOVDisplayChange()
    {
        fovDisplay.text = "" + settings.GetFOVValue();
    }

    public void MasterDisplayChange()
    {
        MasterVolumeDisplay.text = "" + (int)(settings.GetMasterVolume() * 100);
    }

    public void SFXDisplayChange()
    {
        SFXVolumeDisplay.text = "" + (int)(settings.GetSFXVolume() * 100);
    }

    public void CloseSettings()
    {

        settingsUI.enabled = false;
        pauseUI.enabled = true;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
