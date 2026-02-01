using UnityEngine;
using UnityEngine.UI;

public class volumeSlider : MonoBehaviour
{
    // Keeping the enum exactly as it was to preserve Inspector settings
    public enum VolumeType { MASTER_VOLUME, SFX_VOLUME, MUSIC_VOLUME }
    
    [SerializeField] private VolumeType volumeType = VolumeType.MASTER_VOLUME;
    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.onValueChanged.AddListener(HandleVolumeChange);
    }

    private void Start()
    {
        // Initialize the slider value from GlobalSettings when the game starts
        UpdateSliderFromSettings();
        
        // Force an initial update to FMOD to ensure audio matches the slider immediately
        UpdateFMOD(slider.value);
    }

    private void OnEnable()
    {
        // Update the slider UI every time the menu is enabled
        UpdateSliderFromSettings();
    }

    private void UpdateSliderFromSettings()
    {
        if (GlobalSettings.Instance == null) return;

        switch (volumeType)
        {
            case VolumeType.MASTER_VOLUME:
                slider.value = GlobalSettings.Instance.MasterVolume;
                break;
            case VolumeType.SFX_VOLUME:
                slider.value = GlobalSettings.Instance.SFXVolume;
                break;
            case VolumeType.MUSIC_VOLUME:
                slider.value = GlobalSettings.Instance.MusicVolume;
                break;
        }
    }

    public void HandleVolumeChange(float value)
    {
        // 1. Save the data to GlobalSettings (Persistence)
        if (GlobalSettings.Instance != null)
        {
            switch (volumeType)
            {
                case VolumeType.MASTER_VOLUME:
                    GlobalSettings.Instance.MasterVolume = value;
                    break;
                case VolumeType.SFX_VOLUME:
                    GlobalSettings.Instance.SFXVolume = value;
                    break;
                case VolumeType.MUSIC_VOLUME:
                    GlobalSettings.Instance.MusicVolume = value;
                    break;
            }
        }

        // 2. Send the new value to AudioManager (FMOD)
        UpdateFMOD(value);
    }

    private void UpdateFMOD(float value)
    {
        if (AudioManager.Instance == null) return;

        // Map the Enum to the string names expected by AudioManager.cs
        string paramName = "";
        switch (volumeType)
        {
            case VolumeType.MASTER_VOLUME:
                paramName = "Master";
                break;
            case VolumeType.SFX_VOLUME:
                paramName = "SFX";
                break;
            case VolumeType.MUSIC_VOLUME:
                paramName = "Music";
                break;
        }

        AudioManager.Instance.SetFMODVolume(paramName, value);
    }
}