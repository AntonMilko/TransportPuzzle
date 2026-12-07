using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;
using System;

namespace TransportPuzzle.Settings
{
    public class SettingBrightness : MonoBehaviourPunCallbacks
    {
        #region Constants

        private const float MIN_BRIGHTNESS = 0.1f;

        private const float MAX_BRIGHTNESS = 1.0f;

        private const float DEFAULT_BRIGHTNESS = 0.5f;

        private const float BRIGHTNESS_STEP = 0.1f;

        private const string PREFS_KEY_BRIGHT = "Brightness_Bright";

        #endregion

        #region Configuration

        [Header("UI References")]
        [SerializeField]
        private Slider brightnessSlider;

        [Tooltip("The TextMeshPro text that displays the percentage and changes color.")]
        public TextMeshProUGUI volumeText;

        [Header("Colors")]
        [Tooltip("Color for the 'Light' theme (e.g., Black Text, White Background).")]
        public Color lightThemeTextColor = Color.black;
        public Color lightThemeBackgroundColor = Color.white;

        [Tooltip("Color for the 'Dark' theme (e.g., White Text, Black Background).")]
        public Color darkThemeTextColor = Color.white;
        public Color darkThemeBackgroundColor = Color.black;

        [Header("Brightness Settings")]
        [SerializeField] 
        private float contrastThreshold = 0.5f;

        [Header("Settings")]
        [SerializeField]
        private bool syncOverNetwork = false;
        
        #endregion

        #region Properties

        public bool SyncOverNetwork { get; private set; }
        public float BrightBrightness { get; private set; }
        public static SettingBrightness Instance { get; private set; }

        #endregion

        #region Singleton

        public SettingBrightness(bool syncOverNetwork)
        {
            this.SyncOverNetwork = syncOverNetwork;
        }

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            if (volumeText == null)
            {
                Debug.LogError("Volume Text (TextMeshPro) is not assigned!", this.gameObject);
            }

            UpdateVolumeVisuals(brightnessSlider.value);
        }
        
        public void UpdateVolumeVisuals(float value)
        {
            int percentage = Mathf.RoundToInt(value * 100);
            if (volumeText != null)
            {
                volumeText.text = percentage + "%";
            }

            bool useDarkTheme = value >= contrastThreshold;

            if (useDarkTheme)
            {
                if (volumeText != null) volumeText.color = darkThemeTextColor;
            }
            else
            {
                if (volumeText != null) volumeText.color = lightThemeTextColor;
            }
        }

        #endregion

        #region Public Methods

        public float GetBrightness()
        {
            return brightnessSlider.value;
        }

        public void SetBrightness(float value)
        {
            float clampedValue = ClampBrightness(value);

            BrightBrightness = clampedValue;
            UpdateSlider(brightnessSlider, clampedValue);

            SaveSettings();
        }

        #endregion

        #region Private Methods

        private static float ClampBrightness(float value)
        {
            return Mathf.Clamp(value, MIN_BRIGHTNESS, MAX_BRIGHTNESS);
        }

        private void UpdateSlider(Slider slider, float value)
        {
            if (slider != null && Mathf.Abs(slider.value - value) > 0.001f)
            {
                slider.value = value;
            }
        }

        public void SaveSettings()
        {
            PlayerPrefs.SetFloat(PREFS_KEY_BRIGHT, BrightBrightness);
            PlayerPrefs.Save();
        }

        public void LoadSettings()
        {
            BrightBrightness = PlayerPrefs.GetFloat(PREFS_KEY_BRIGHT, DEFAULT_BRIGHTNESS);
        }

        #endregion

        #region Debug

        public void DebugLogSettings()
        {
            Debug.Log("═══════════════════════════════");
            Debug.Log("📊 Настройки яркости");
            Debug.Log($"Яркость: {BrightBrightness:F2}x");
            Debug.Log("═══════════════════════════════");
        }

        #endregion
    }
}