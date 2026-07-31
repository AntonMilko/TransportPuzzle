using Photon.Pun;
using UnityEngine;

public class Settings : MonoBehaviourPunCallbacks
{
    [Header("UI Panels")]
    [SerializeField]
    private GameObject settingsMenuPanel;

    [Header("UI Settings")]
    [SerializeField]
    private GameObject settingsButton;

    [Header("Settings")]
    [SerializeField]
    private bool syncOverNetwork = false;

    public bool SyncOverNetwork { get => syncOverNetwork; set => syncOverNetwork = value; }

    void Start()
    {
        // Ensure the Settings menu is hidden at start
        if (settingsMenuPanel != null)
        {
            settingsMenuPanel.SetActive(false);
        }
    }

    /// <summary>
    /// Called by the 'Settings' button.
    /// Hides the Main Menu and shows the Settings Menu.
    /// </summary>
    public void OpenSettings()
    {
        if (settingsMenuPanel != null)
        {
            settingsMenuPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Called by a 'Back' or 'Reset' button in the Settings Menu.
    /// Hides the Settings Menu and shows the Main Menu.
    /// </summary>
    public void ResetSettingsPanel()
    {
        if (settingsMenuPanel != null)
        {
            settingsMenuPanel.SetActive(false);
        }
    }
}