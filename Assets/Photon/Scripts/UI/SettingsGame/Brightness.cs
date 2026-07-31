using UnityEngine;
using UnityEngine.UI; // Required for UI elements
using Photon.Pun;     // Required for PUN
using Photon.Realtime;
using System; // Required for PUN callbacks

/// <summary>
/// Manages screen brightness using a black overlay.
/// Supports both local adjustment and network synchronization.
/// </summary>
[RequireComponent(typeof(PhotonView))]
public class BrightnessManager : MonoBehaviourPunCallbacks
{
    [Header("UI References")]
    [SerializeField]
    private Slider brightnessSlider;

    [Header("Brightness Settings")]
    [SerializeField]
    private float minBrightness = 0.1f;
    [SerializeField]
    private float maxBrightness = 1.0f;
    [SerializeField]
    private float transitionSpeed = 0.5f;
    [SerializeField]
    private float transitionDelay = 0.1f;
    [SerializeField]
    private float transitionTime = 0.5f;

    [Header("Settings")]
    [SerializeField]
    private bool syncOverNetwork = false;

    public BrightnessManager(bool syncOverNetwork)
    {
        this.SyncOverNetwork = syncOverNetwork;
    }



    // The current darkness level (0 = Bright, 1 = Dark)
    private float darknessLevel = 0f;

    public bool SyncOverNetwork { get => syncOverNetwork; set => syncOverNetwork = value; }
    public float MinBrightness { get => minBrightness; set => minBrightness = value; }
    public float MaxBrightness { get => maxBrightness; set => maxBrightness = value; }
    public float TransitionSpeed { get => transitionSpeed; set => transitionSpeed = value; }
    public float TransitionDelay { get => transitionDelay; set => transitionDelay = value; }
    public float TransitionTime { get => transitionTime; set => transitionTime = value; }

    void Start()
    {
        // Setup the Slider
        if (brightnessSlider != null)
        {
            // Remove existing listeners to prevent duplicates
            brightnessSlider.onValueChanged.RemoveListener(OnSliderValueChanged);

            // Add listener
            brightnessSlider.onValueChanged.AddListener(OnSliderValueChanged);

            // Set initial value
            brightnessSlider.value = darknessLevel;
        }
    }

    /// <summary>
    /// Called when the UI Slider value changes.
    /// </summary>
    /// <param name="value">The new value of the slider (0 to 1).</param>
    public void OnSliderValueChanged(float value)
    {
        SetDarkness(value);
    }

    /// <summary>
    /// Sets the darkness level.
    /// </summary>
    /// <param name="level">0.0 (Bright) to 1.0 (Dark).</param>
    public void SetDarkness(float level)
    {
        // Clamp value between 0 and 1
        darknessLevel = Mathf.Clamp01(level);

        // Update the local visuals immediately
        UpdateOverlayVisuals(darknessLevel);

        // If network sync is enabled and we are the Master Client (or have permission),
        // send the update to everyone.
        if (SyncOverNetwork && PhotonNetwork.IsConnected)
        {
            // We use an RPC to call the update on all clients
            photonView.RPC("RpcUpdateDarkness", RpcTarget.All, darknessLevel);
        }
    }

    private void UpdateOverlayVisuals(float darknessLevel)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Photon RPC: Called on all clients to synchronize the darkness level.
    /// </summary>
    [PunRPC]
    private void RpcUpdateDarkness(float level)
    {
        // Update local variable
        darknessLevel = level;

        // Update visuals
        UpdateOverlayVisuals(darknessLevel);
    }

    // Clean up listeners when disabled/destroyed
    void OnDestroy()
    {
        if (brightnessSlider != null)
        {
            brightnessSlider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }
    }
}