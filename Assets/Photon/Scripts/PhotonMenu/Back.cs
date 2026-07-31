using UnityEngine;
using Photon.Pun; // Required for PUN

public class Back : MonoBehaviourPunCallbacks
{
    [Header("UI Panels")]
    [Tooltip("The Create (Join) Room Menu Panel.")]
    public GameObject createJoinRoomMenuPanel;

    /// <summary>
    /// Called by the 'Back' button in the Create Room Menu.
    /// Resets the UI to the Create/Join Menu.
    /// </summary>
    public void OnClickBackButton()
    {
        // 1. Handle UI Navigation
        ResetCreateJoinMenuPanel();

        // 2. Handle Network State
        // If we are currently in a room (e.g., just created one), we must leave it.
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }
    }

    /// <summary>
    /// Hides the Create Room panel and shows the Create/Join Menu.
    /// </summary>
    public void ResetCreateJoinMenuPanel()
    {
        if (createJoinRoomMenuPanel != null)
        {
            createJoinRoomMenuPanel.SetActive(true);
        }
    }

    // Optional: Callback to ensure clean state if we were in a room
    public override void OnLeftRoom()
    {
        Debug.Log("Left room successfully. Returned to Menu.");
    }
}