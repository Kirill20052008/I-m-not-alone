using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Settings : MonoBehaviour
{
    [Header("🔊 Аудио")]
    public AudioMixer audioMixer;
    public Slider volumeSlider;

    [Header("📱 Разрешение")]
    public TMP_Dropdown resolutionDropdown;

    [Header("⚙️ Качество")]
    public TMP_Dropdown qualityDropdown;

    [Header("🎮 ПАНЕЛИ")]
    public GameObject settingsPanel;
    public GameObject menuButtons;

    [Header("🔘 TEXT кнопок меню (3 текста!)")]
    public Text[] menuButtonTexts = new Text[3];                    // Legacy Text
    public TMPro.TextMeshProUGUI[] menuButtonTMPTexts = new TextMeshProUGUI[3];  // TMP Text

    [Header("📛 НАЗВАНИЕ ИГРЫ")]
    public TMPro.TextMeshProUGUI gameTitleText;     // TMP название
    public Text gameTitleLegacyText;                // Legacy название

    float currentVolume;
    Resolution[] resolutions;

    void Start()
    {
        LoadResolutions();
        LoadSettings();
    }

    void LoadResolutions()
    {
        if (resolutionDropdown == null) return;

        resolutionDropdown.ClearOptions();
        List<string> options = new List<string>();
        resolutions = Screen.resolutions;
        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = $"{resolutions[i].width}x{resolutions[i].height}";
            if (!options.Contains(option))
            {
                options.Add(option);
                if (resolutions[i].width == Screen.currentResolution.width &&
                    resolutions[i].height == Screen.currentResolution.height)
                {
                    currentResolutionIndex = options.Count - 1;
                }
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
    }

    public void SetVolume(float volume)
    {
        audioMixer.SetFloat("Volume", volume);
        currentVolume = volume;
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    public void SetResolution(int resolutionIndex)
    {
        if (resolutions != null && resolutionIndex < resolutions.Length)
        {
            Resolution resolution = resolutions[resolutionIndex];
            Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
        }
    }

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
    }

    // ✅ ТОЛЬКО TEXT кнопок + НАЗВАНИЕ → ПРОЗРАЧНЫЕ!
    private void SetMenuButtonTextsAlpha(float alpha)
    {
        // Legacy Text кнопок (белый)
        for (int i = 0; i < menuButtonTexts.Length; i++)
        {
            if (menuButtonTexts[i] != null)
                menuButtonTexts[i].color = new Color(1f, 1f, 1f, alpha);
        }

        // TMP Text кнопок (МАКСИМАЛЬНО КРАСНЫЙ!)
        for (int i = 0; i < menuButtonTMPTexts.Length; i++)
        {
            if (menuButtonTMPTexts[i] != null)
                menuButtonTMPTexts[i].color = new Color(1f, 0f, 0f, alpha);  // 🔥 Макс. красный!
        }

        // ✅ НАЗВАНИЕ ИГРЫ (красный)
        if (gameTitleText != null)
            gameTitleText.color = new Color(1f, 0f, 0f, alpha);

        if (gameTitleLegacyText != null)
            gameTitleLegacyText.color = new Color(1f, 0f, 0f, alpha);
    }

    // ✅ ОТКРЫТЬ НАСТРОЙКИ (текст кнопок + название тусклое!)
    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);

        // ✅ ТОЛЬКО TEXT кнопок + НАЗВАНИЕ → alpha 0f!
        SetMenuButtonTextsAlpha(0f);
    }

    // ✅ ЗАКРЫТЬ НАСТРОЙКИ (текст кнопок + название яркие!)
    public void ExitSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        // ✅ ТОЛЬКО TEXT кнопок + НАЗВАНИЕ → alpha 1.0!
        SetMenuButtonTextsAlpha(1f);
    }

    // ✅ ТОЛЬКО СОХРАНЕНИЕ! НЕ выходит из настроек!
    public void SaveSettings()
    {
        PlayerPrefs.SetInt("QualitySettingPreference", qualityDropdown.value);
        PlayerPrefs.SetInt("ResolutionPreference", resolutionDropdown.value);
        PlayerPrefs.SetInt("FullscreenPreference", System.Convert.ToInt32(Screen.fullScreen));
        PlayerPrefs.SetFloat("VolumePreference", currentVolume);
        PlayerPrefs.Save();

        // ✅ УБРАЛ ExitSettings()! Только сохранение!
    }

    public void LoadSettings()
    {
        if (PlayerPrefs.HasKey("QualitySettingPreference"))
        {
            qualityDropdown.value = PlayerPrefs.GetInt("QualitySettingPreference");
            SetQuality(qualityDropdown.value);
        }
        else
        {
            qualityDropdown.value = 3;
            SetQuality(3);
        }

        if (PlayerPrefs.HasKey("ResolutionPreference"))
        {
            resolutionDropdown.value = PlayerPrefs.GetInt("ResolutionPreference");
            SetResolution(resolutionDropdown.value);
        }

        if (PlayerPrefs.HasKey("FullscreenPreference"))
        {
            Screen.fullScreen = System.Convert.ToBoolean(PlayerPrefs.GetInt("FullscreenPreference"));
        }
        else
        {
            Screen.fullScreen = true;
        }

        if (PlayerPrefs.HasKey("VolumePreference"))
        {
            float savedVolume = PlayerPrefs.GetFloat("VolumePreference");
            volumeSlider.value = savedVolume;
            SetVolume(savedVolume);
        }
        else
        {
            volumeSlider.value = 0f;
            SetVolume(0f);
        }
    }
}
