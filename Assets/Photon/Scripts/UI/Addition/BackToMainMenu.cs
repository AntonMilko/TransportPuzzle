using UnityEngine;
using Photon.Pun; // Required for PUN

public class BackToMainMenu : MonoBehaviourPunCallbacks
{
    [Header("UI Panels")]
    [Tooltip("The Main Menu Panel.")]
    public GameObject mainMenuPanel;

    /// <summary>
    /// Called by the 'Back' button in the Folders Save panel.
    /// Resets the UI to the Main Menu.
    /// </summary>
    public void OnClickBackButton()
    {
        // 1. Handle UI Navigation
        ResetMainMenuPanel();

        // 2. Handle Network State
        // If we are connected to a room (e.g., from a previous session),
        // we should leave it to return to a clean state.
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }
        // Note: We do NOT disconnect from the Master Server here.
        // Staying connected allows for faster matchmaking if the player clicks "Game" again.
    }

    /// <summary>
    /// Hides the Folders Save panel and shows the Main Menu.
    /// </summary>
    public void ResetMainMenuPanel()
    {
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
    }

    // Optional: Callback to ensure clean state if we were in a room
    public override void OnLeftRoom()
    {
        Debug.Log("Left room successfully. Ready for Main Menu.");
    }
}
