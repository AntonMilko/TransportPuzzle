using UnityEngine;
using Photon.Pun; // Required for PUN

public class ExitFromTeam : MonoBehaviourPunCallbacks
{
    [Header("UI Panels")]
    [Tooltip("The Create Room Menu Panel.")]
    public GameObject createRoomMenuPanel;

    [Tooltip("The Join Room Menu Panel.")]
    public GameObject joinRoomMenuPanel;

    // Internal flag to remember if we were the master
    private bool wasMasterClient;

    /// <summary>
    /// Called by the 'Exit' button in the Room Menu.
    /// Leaves the room.
    /// </summary>
    public void OnClickExitButton()
    {
        // Check if we are the Master Client before leaving
        if (PhotonNetwork.IsMasterClient)
        {
            wasMasterClient = true;
            Debug.Log("Exiting as Team Creator.");
        }
        else
        {
            wasMasterClient = false;
            Debug.Log("Exiting as Team Member.");
        }

        // Leave the Photon Room
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }
        else
        {
            // If not in a room, just switch UI immediately
            HandleNavigation();
        }
    }

    // --- PUN CALLBACKS ---

    public override void OnLeftRoom()
    {
        // Called after successfully leaving the room.
        // Now we switch the UI based on our previous role.
        HandleNavigation();

        Debug.Log("Left team successfully.");
    }

    // --- UI LOGIC ---

    private void HandleNavigation()
    {
        // Show the appropriate menu
        if (wasMasterClient)
        {
            // Go back to Create Room Menu
            if (createRoomMenuPanel != null)
            {
                createRoomMenuPanel.SetActive(true);
            }
            if (joinRoomMenuPanel != null)
            {
                joinRoomMenuPanel.SetActive(false);
            }
        }
        else
        {
            // Go back to Join Room Menu
            if (joinRoomMenuPanel != null)
            {
                joinRoomMenuPanel.SetActive(true);
            }
            if (createRoomMenuPanel != null)
            {
                createRoomMenuPanel.SetActive(false);
            }
        }
    }
}