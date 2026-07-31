using UnityEngine;
using Photon.Pun; // Required for PUN
using Photon.Realtime; // Required for Room Options
using TMPro; // Required for TextMeshPro

public class CallTeam : MonoBehaviourPunCallbacks
{
    [Header("UI References")]
    [Tooltip("The TextMeshPro Input Field where the player types the team name.")]
    public TMP_InputField teamNameInputField;

    [Header("Settings")]
    [Tooltip("The maximum number of players allowed in the team.")]
    public byte maxPlayers = 5;

    /// <summary>
    /// Called by the 'Call Team' (Join) button.
    /// Reads the input field and attempts to join the room.
    /// </summary>
    public void OnClickCallTeamButton()
    {
        // 1. Validate Input
        if (teamNameInputField == null || string.IsNullOrEmpty(teamNameInputField.text))
        {
            Debug.LogWarning("Team Name is empty!");
            return;
        }

        string roomName = teamNameInputField.text;

        // 2. Attempt to join the room
        Debug.Log("Attempting to join team: " + roomName);
        PhotonNetwork.JoinRoom(roomName);
    }

    /// <summary>
    /// Resets (Clears) the text in the Input Field.
    /// Call this from a 'Cancel' or 'Reset' button.
    /// </summary>
    public void ResetInputField()
    {
        if (teamNameInputField != null)
        {
            teamNameInputField.text = "";
        }
    }

    // --- PUN CALLBACKS ---

    public override void OnJoinedRoom()
    {
        Debug.Log("Successfully joined team: " + PhotonNetwork.CurrentRoom.Name);

        // Logic to load the game scene would go here
        // PhotonNetwork.LoadLevel("GameScene");
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Failed to join team: " + message);

        // Optional: Automatically create the room if it doesn't exist?
        // PhotonNetwork.CreateRoom(roomName, new RoomOptions { MaxPlayers = maxPlayers });
    }
}