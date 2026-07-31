using Photon.Pun;
using UnityEngine;

public class Continue : MonoBehaviourPunCallbacks
{
    [Header("UI Panels")]
    [Tooltip("The Game UI Panel (HUD).")]
    public GameObject gameUIPanel;

    [Header("UI Settings")]
    [SerializeField]
    private GameObject continueButton;

    [Header("Settings")]
    [SerializeField]
    private bool syncOverNetwork = false;

    public bool SyncOverNetwork { get => syncOverNetwork; set => syncOverNetwork = value; }

    /// <summary>
    /// Called by the 'Continue' button.
    /// Hides the menu and shows the Game UI.
    /// </summary>
    public void OnClickContinueButton()
    {
        // Show the Game UI
        if (gameUIPanel != null)
        {
            gameUIPanel.SetActive(true);
        }

        // Optional: Unlock the cursor if it was locked
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}