using UnityEngine;
using UnityEngine.UI;

public class SavingSettingsGame : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Assign the Slider that controls Brightness.")]
    public Slider brightnessSlider;

    [Tooltip("Assign the Slider that controls Mouse Sensitivity.")]
    public Slider sensitivitySlider;

    // Keys used to identify data in PlayerPrefs
    private const string KEY_BRIGHTNESS = "Settings_Brightness";
    private const string KEY_SENSITIVITY = "Settings_Sensitivity";

    // Flag to ensure we don't save settings before they have been loaded
    private bool settingsLoaded = false;

    void Awake()
    {
        // Keep this GameObject alive when loading new scenes (Optional)
        // DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        // Load the saved settings immediately when the game starts
        LoadSettings();
        settingsLoaded = true;
    }

    // Called when the player quits the game
    private void OnApplicationQuit()
    {
        SaveSettings();
    }

    // Called when the application loses focus (e.g., player tabs out)
    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && settingsLoaded)
        {
            SaveSettings();
        }
    }

    /// <summary>
    /// Saves the current values of the sliders to the system registry.
    /// </summary>
    public void SaveSettings()
    {
        if (brightnessSlider != null)
        {
            PlayerPrefs.SetFloat(KEY_BRIGHTNESS, brightnessSlider.value);
        }

        if (sensitivitySlider != null)
        {
            PlayerPrefs.SetFloat(KEY_SENSITIVITY, sensitivitySlider.value);
        }

        // Writes the saved preferences to disk
        PlayerPrefs.Save();

        Debug.Log("Game Settings Saved Successfully.");
    }

    /// <summary>
    /// Loads the saved values and applies them to the sliders.
    /// </summary>
    public void LoadSettings()
    {
        // 1. Load Brightness
        if (brightnessSlider != null)
        {
            if (PlayerPrefs.HasKey(KEY_BRIGHTNESS))
            {
                brightnessSlider.value = PlayerPrefs.GetFloat(KEY_BRIGHTNESS);
            }
            else
            {
                // If no save exists, ensure it matches the default value in the Inspector
                // (Optional: You can force a specific default here if needed)
            }
        }

        // 2. Load Sensitivity
        if (sensitivitySlider != null)
        {
            if (PlayerPrefs.HasKey(KEY_SENSITIVITY))
            {
                sensitivitySlider.value = PlayerPrefs.GetFloat(KEY_SENSITIVITY);
            }
        }

        Debug.Log("Game Settings Loaded.");
    }

    /// <summary>
    /// Resets settings to defaults by deleting the saved keys and reloading.
    /// </summary>
    public void ResetSettings()
    {
        PlayerPrefs.DeleteKey(KEY_BRIGHTNESS);
        PlayerPrefs.DeleteKey(KEY_SENSITIVITY);

        // Reloads the default values from the Inspector
        LoadSettings();

        Debug.Log("Settings Reset to Defaults.");
    }
}