using UnityEngine;
using UnityEngine.UI;
using TMPro; // Required for TextMeshPro

/// <summary>
/// Adjusts volume UI visuals using TextMeshPro.
/// Changes text/background colors for contrast and updates percentage text.
/// </summary>
public class TextVolumeContrast : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("The slider that controls the volume.")]
    public Slider volumeSlider;

    [Tooltip("The background image that changes color.")]
    public Image backgroundPanel;

    [Tooltip("The TextMeshPro text that displays the percentage and changes color.")]
    public TextMeshProUGUI volumeText;

    [Header("Colors")]
    [Tooltip("Color for the 'Light' theme (e.g., Black Text, White Background).")]
    public Color lightThemeTextColor = Color.black;
    public Color lightThemeBackgroundColor = Color.white;

    [Tooltip("Color for the 'Dark' theme (e.g., White Text, Black Background).")]
    public Color darkThemeTextColor = Color.white;
    public Color darkThemeBackgroundColor = Color.black;

    [Header("Settings")]
    [Tooltip("The threshold (0.0 to 1.0) where the theme switches. " +
             "0.5 means it switches at 50% volume.")]
    [Range(0f, 1f)]
    public float contrastThreshold = 0.5f;

    void Start()
    {
        // Ensure we have the necessary components
        if (volumeSlider == null)
        {
            Debug.LogError("Volume Slider is not assigned!", this.gameObject);
            return;
        }
        if (volumeText == null)
        {
            Debug.LogError("Volume Text (TextMeshPro) is not assigned!", this.gameObject);
        }

        // Add listener to handle slider value changes
        volumeSlider.onValueChanged.AddListener(UpdateVolumeVisuals);

        // Initialize visuals immediately based on current slider value
        UpdateVolumeVisuals(volumeSlider.value);
    }

    /// <summary>
    /// Called when the slider value changes.
    /// Updates the text percentage, text color, and background color.
    /// </summary>
    public void UpdateVolumeVisuals(float value)
    {
        // 1. Update the Text with the percentage
        int percentage = Mathf.RoundToInt(value * 100);
        if (volumeText != null)
        {
            volumeText.text = percentage + "%";
        }

        // 2. Determine Theme based on threshold
        // If value is less than threshold, use Light Theme (Black text on White bg)
        // If value is greater than or equal to threshold, use Dark Theme (White text on Black bg)
        bool useDarkTheme = value >= contrastThreshold;

        // 3. Apply Colors
        if (useDarkTheme)
        {
            // Apply Dark Theme
            if (volumeText != null) volumeText.color = darkThemeTextColor;
            if (backgroundPanel != null) backgroundPanel.color = darkThemeBackgroundColor;
        }
        else
        {
            // Apply Light Theme
            if (volumeText != null) volumeText.color = lightThemeTextColor;
            if (backgroundPanel != null) backgroundPanel.color = lightThemeBackgroundColor;
        }
    }

    void OnDestroy()
    {
        // Clean up the listener when the script is destroyed to prevent memory leaks
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(UpdateVolumeVisuals);
        }
    }
}