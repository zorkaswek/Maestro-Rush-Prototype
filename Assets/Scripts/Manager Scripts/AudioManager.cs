using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    private VCA masterVCA;
    private VCA musicVCA;
    private VCA sfxVCA;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // Try to load immediately in Awake, but FMOD might not be ready yet.
        // That is okay, the SetFMODVolume function below handles the backup plan.
    }

    private void Start()
    {
        InitializeVCAs();
    }

    private void InitializeVCAs()
    {
        // Only fetch if they aren't valid yet
        if (!masterVCA.isValid()) masterVCA = RuntimeManager.GetVCA("vca:/Master");
        if (!musicVCA.isValid()) musicVCA = RuntimeManager.GetVCA("vca:/Music");
        if (!sfxVCA.isValid()) sfxVCA = RuntimeManager.GetVCA("vca:/SFX");
    }

    public void SetFMODVolume(string volumeType, float sliderValue)
    {
        // Ensure VCAs are ready before setting volume
        InitializeVCAs();

        switch (volumeType)
        {
            case "Master":
                if (masterVCA.isValid()) masterVCA.setVolume(sliderValue);
                break;
            case "Music":
                if (musicVCA.isValid()) musicVCA.setVolume(sliderValue);
                break;
            case "SFX":
                if (sfxVCA.isValid()) sfxVCA.setVolume(sliderValue);
                break;
        }
    }
}