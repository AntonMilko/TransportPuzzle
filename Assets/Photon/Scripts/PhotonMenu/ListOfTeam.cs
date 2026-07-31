using System.Collections.Generic;
using UnityEngine;
using Photon.Pun; // Required for PUN
using Photon.Realtime; // Required for Room Info
using TMPro; // Required for TextMeshPro
using UnityEngine.UI;

public class ListOfTeams : MonoBehaviourPunCallbacks
{
    [Header("UI References")]
    [Tooltip("The Content panel (with Vertical Layout Group) where team buttons will be spawned.")]
    public Transform teamListContent;

    [Tooltip("The prefab for a single team button. Must have a TextMeshProUGUI component.")]
    public GameObject teamButtonPrefab;

    [Header("Settings")]
    [Tooltip("Optional: Filter rooms by name (e.g., only show rooms starting with 'Team_').")]
    public TextMeshProUGUI teamNamePrefix;

    // Cache for the buttons we create so we can clear them later
    private List<GameObject> spawnedButtons = new List<GameObject>();

    public string TeamNamePrefix { get; private set; }

    void Start()
    {
        // Clear any existing buttons when we start
        ClearRoomList();
    }

    // Called by PUN when the list of rooms changes (updated, added, removed)
    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        ClearRoomList();

        foreach (RoomInfo room in roomList)
        {
            // Filter: Only show rooms that are open and visible
            // Also apply the optional name prefix filter
            if (room.RemovedFromList || !room.IsOpen || !room.IsVisible)
                continue;

            if (!string.IsNullOrEmpty(TeamNamePrefix) && !room.Name.StartsWith(TeamNamePrefix))
                continue;

            // Create a new button for this room
            GameObject newButton = Instantiate(teamButtonPrefab, teamListContent);

            // Get the TextMeshPro component and set the text to the Room Name
            TextMeshProUGUI buttonText = newButton.GetComponent<TextMeshProUGUI>();
            if (buttonText != null)
            {
                buttonText.text = room.Name + " (" + room.PlayerCount + "/" + room.MaxPlayers + ")";
            }

            // Add a listener to the button to join the room when clicked
            Button btnComponent = newButton.GetComponent<Button>();
            if (btnComponent != null)
            {
                string roomName = room.Name; // Local copy for the closure
                btnComponent.onClick.AddListener(() => OnClickTeamName(roomName));
            }

            spawnedButtons.Add(newButton);
        }
    }

    /// <summary>
    /// Clears the current list of buttons from the UI.
    /// </summary>
    private void ClearRoomList()
    {
        foreach (GameObject button in spawnedButtons)
        {
            if (button != null)
            {
                Destroy(button);
            }
        }
        spawnedButtons.Clear();
    }

    /// <summary>
    /// Called when a team name button is clicked.
    /// Attempts to join the selected room.
    /// </summary>
    public void OnClickTeamName(string roomName)
    {
        Debug.Log("Attempting to join team: " + roomName);
        PhotonNetwork.JoinRoom(roomName);
    }

    // Optional: Handle success or failure
    public override void OnJoinedRoom()
    {
        Debug.Log("Successfully joined team: " + PhotonNetwork.CurrentRoom.Name);
        // Logic to load game scene would go here
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Failed to join team: " + message);
    }
}