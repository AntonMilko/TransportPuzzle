using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;
using System;

namespace TransportPuzzle.Settings
{
    public class SettingSensitivity : MonoBehaviourPunCallbacks
    {
        #region Constants

        private const float MIN_SENSITIVITY = 0.1f;

        private const float MAX_SENSITIVITY = 1.0f;

        private const float DEFAULT_SENSITIVITY = 0.5f;

        private const float SENSITIVITY_STEP = 0.1f;

        private const string PREFS_KEY_MOVEMENT = "Sensitivity_Movement";

        #endregion

        #region Configuration

        [Header("UI Elements")]
        [Tooltip("The Slider component that controls the sensitivity.")]
        [SerializeField] private Slider movementSensitivitySlider;

        [Tooltip("The TextMeshPro text that displays the percentage and changes color.")]
        public TextMeshProUGUI volumeText;

        [Header("Colors")]
        [Tooltip("Color for the 'Light' theme (e.g., Black Text, White Background).")]
        public Color lightThemeTextColor = Color.black;
        public Color lightThemeBackgroundColor = Color.white;

        [Tooltip("Color for the 'Dark' theme (e.g., White Text, Black Background).")]
        public Color darkThemeTextColor = Color.white;
        public Color darkThemeBackgroundColor = Color.black;

        [Header("Sensitivity Settings")]
        [SerializeField] 
        private float contrastThreshold = 0.5f;

        [Header("Settings")]
        [SerializeField]
        private bool syncOverNetwork = false;
        
        #endregion

        #region Properties

        public float MovementSensitivity { get; private set; }
        public bool SyncOverNetwork { get; private set; }
        public static SettingSensitivity Instance { get; private set; }

        #endregion

        #region Singleton

        public SettingSensitivity(bool syncOverNetwork)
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

            LoadSettings();
            UpdateUI();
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

        public float GetSensitivity()
        {
            return movementSensitivitySlider.value;
        }

        public void SetSensitivity(float value)
        {
            float clampedValue = ClampSensitivity(value);

            MovementSensitivity = clampedValue;
            UpdateSlider(movementSensitivitySlider, clampedValue);

            SaveSettings();
        }

        #endregion

        #region Private Methods

        private static float ClampSensitivity(float value)
        {
            return Mathf.Clamp(value, MIN_SENSITIVITY, MAX_SENSITIVITY);
        }

        private void UpdateSlider(Slider slider, float value)
        {
            if (slider != null && Mathf.Abs(slider.value - value) > 0.001f)
            {
                slider.value = value;
            }
        }

        private void UpdateUI()
        {
            UpdateSlider(movementSensitivitySlider, MovementSensitivity);
        }

        public void SaveSettings()
        {
            PlayerPrefs.SetFloat(PREFS_KEY_MOVEMENT, MovementSensitivity);
            PlayerPrefs.Save();
        }

        public void LoadSettings()
        {
            MovementSensitivity = PlayerPrefs.GetFloat(PREFS_KEY_MOVEMENT, DEFAULT_SENSITIVITY);
        }

        #endregion

        #region Debug

        public void DebugLogSettings()
        {
            Debug.Log("═══════════════════════════════");
            Debug.Log("📊 Настройки чувствительности");
            Debug.Log($"Движение: {MovementSensitivity:F2}x");
            Debug.Log("═══════════════════════════════");
        }

        #endregion
    }
}