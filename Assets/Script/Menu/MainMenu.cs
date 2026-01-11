using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Scene Management")]
    public string gameSceneName;
    public GameObject menuCanvas;

    [Header("Audio Settings")]
    public AudioMixer mainMixer;
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Graphics Settings")]
    public TMP_Dropdown resolutionDropdown;
    public TMP_Dropdown qualityDropdown;
    public Toggle fullscreenToggle;

    [Header("GameObject")]
    public GameObject Button; 
    public GameObject settingPanel;

    private Resolution[] resolutions;

    void Start()
    {
        Button.SetActive(true);
        settingPanel.SetActive(false);
        SetupResolutionDropdown();
        SetupGraphicsDropdown();
        
        // Load saved settings
        LoadSettings();
    }

    #region Scene Control
    public void StartGame()
    {
        if (LoadingScreen.Instance != null)
        {
            LoadingScreen.Instance.LoadAScene(gameSceneName);
            menuCanvas.SetActive(false);
        }
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game Exited");
    }

    public void SettingGame()
    {
        settingPanel.SetActive(true);
        Button.SetActive(false);
    }

    public void MenuGame()
    {
        settingPanel.SetActive(false);
        Button.SetActive(true);
    }
    #endregion

    #region Graphics Settings
    private void SetupResolutionDropdown()
    {
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);

            // Default check based on screen
            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        
        // Overwrite default index if a saved preference exists
        int savedRes = PlayerPrefs.GetInt("ResolutionIndex", currentResolutionIndex);
        resolutionDropdown.value = savedRes;
        resolutionDropdown.RefreshShownValue();
    }

    private void SetupGraphicsDropdown()
    {
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        
        // Load saved quality or default to current
        int savedQuality = PlayerPrefs.GetInt("QualityIndex", QualitySettings.GetQualityLevel());
        qualityDropdown.value = savedQuality;
        qualityDropdown.RefreshShownValue();
        QualitySettings.SetQualityLevel(savedQuality);
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution res = resolutions[resolutionIndex];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
        
        // Save choice
        PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
    }

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
        
        // Save choice
        PlayerPrefs.SetInt("QualityIndex", qualityIndex);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        
        // Save choice (1 for true, 0 for false)
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
    }
    #endregion

    #region Audio Settings
    public void SetMusicVolume(float volume)
    {
        mainMixer.SetFloat("MusicVol", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        mainMixer.SetFloat("SFXVol", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }
    #endregion

    private void LoadSettings()
    {
        // --- AUDIO ---
        // Load volume (default to 0.75f if not found)
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        musicSlider.value = musicVol;
        SetMusicVolume(musicVol);

        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
        sfxSlider.value = sfxVol;
        SetSFXVolume(sfxVol);

        // --- GRAPHICS ---
        // Load fullscreen (default to 1 = true)
        bool isFullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        fullscreenToggle.isOn = isFullscreen;
        Screen.fullScreen = isFullscreen;

        // Resolution and Quality are handled in their respective Setup methods to avoid conflicts
    }
}