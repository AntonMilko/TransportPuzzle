using UnityEngine;
using Photon.Pun; // Required for PUN
using Photon.Realtime; // Required for Room Options
using TMPro; // Required for TextMeshPro

public class CallTeam : MonoBehaviourPunCallbacks
{
    [Header("UI References")]
    [Tooltip("The TextMeshPro Input Field where the player types the team name.")]
    public TextMeshProUGUI teamNameText;

    [Tooltip("The GameObject creating the room.")]
    [SerializeField] GameObject createRoomMenu;

    [Tooltip("The GameObject the room menu.")]
    [SerializeField] GameObject roomMenu;

    [Header("Settings")]
    [Tooltip("The maximum number of players allowed in the team.")]
    public byte maxPlayers = 5;

    /// <summary>
    /// Called by the 'Call Team' (Join) button.
    /// Reads the input field and attempts to join the room.
    /// </summary>
    public void OnClickCallTeamButton()
    {
        RoomOptions RO = new RoomOptions() { MaxPlayers = maxPlayers };
        // 1. Validate Input
        if (teamNameText == null || string.IsNullOrEmpty(teamNameText.text))
        {
            Debug.LogWarning("Team Name is empty!");
            return;
        }

        string roomName = teamNameText.text;

        // 2. Attempt to join the room
        Debug.Log("Attempting to join team: " + roomName);
        PhotonNetwork.CreateRoom(roomName, RO);
        createRoomMenu.SetActive(false);
        roomMenu.SetActive(true);
    }

    // --- PUN CALLBACKS ---

    public override void OnCreatedRoom()
    {
        Debug.Log("Successfully created team: " + PhotonNetwork.CurrentRoom.Name);

        // Logic to load the game scene would go here
        // PhotonNetwork.LoadLevel("GameScene");
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Failed to create team: " + message);

        // Optional: Automatically create the room if it doesn't exist?
        // PhotonNetwork.CreateRoom(roomName, new RoomOptions { MaxPlayers = maxPlayers });
    }
}