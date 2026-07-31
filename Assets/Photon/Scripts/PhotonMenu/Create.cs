using UnityEngine;
using Photon.Pun; // Required for PUN
using Photon.Realtime; // Required for Room Options

public class Create : MonoBehaviourPunCallbacks
{
    [Header("UI Panels")]
    [Tooltip("The Room Menu Panel (Lobby).")]
    public GameObject roomMenuPanel;

    [Tooltip("The maximum number of players allowed in the room.")]
    public byte maxPlayers = 5;
    private string roomName;

    /// <summary>
    /// Called by the 'Create Team' button.
    /// Creates the Photon Room and switches the UI.
    /// </summary>
    public void OnClickCreateTeamButton()
    {
        // Create the Room
        RoomOptions options = new RoomOptions { MaxPlayers = maxPlayers };
        PhotonNetwork.CreateRoom(roomName, options);

        Debug.Log("Attempting to create room: " + roomName);
    }

    /// <summary>
    /// Called by a 'Back' button in the Room Menu.
    /// Leaves the room and resets the UI to the Create Room Menu.
    /// </summary>
    public void ResetRoomMenuPanel()
    {
        // 1. Leave the Photon Room
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }
        else
        {
            // If not in a room, just switch UI immediately
            SwitchToCreateMenu();
        }
    }

    // --- PUN CALLBACKS ---

    public override void OnCreatedRoom()
    {
        Debug.Log("Room created successfully: " + PhotonNetwork.CurrentRoom.Name);

        // Switch UI to the Room Menu (Lobby)
        SwitchToRoomMenu();
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Failed to create room: " + message);
        // UI remains on Create Room Menu so the user can try again
    }

    public override void OnLeftRoom()
    {
        Debug.Log("Left the room.");
        // Switch UI back to Create Room Menu
        SwitchToCreateMenu();
    }

    // --- UI HELPERS ---

    private void SwitchToRoomMenu()
    {
        if (roomMenuPanel != null) roomMenuPanel.SetActive(true);
    }

    private void SwitchToCreateMenu()
    {
        if (roomMenuPanel != null) roomMenuPanel.SetActive(false);
    }
}