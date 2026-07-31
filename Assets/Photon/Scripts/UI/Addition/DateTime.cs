using System;
using Photon.Pun; // Required for PUN
using Photon.Realtime; // Required for Room Options
using UnityEngine;
using TMPro; // Required for TextMeshPro

public class DateTime : MonoBehaviourPunCallbacks
{
    [Header("UI References")]
    [Tooltip("The TextMeshPro - Text (UI) element to display the date and time.")]
    public TextMeshProUGUI dateAndTimeText;

    [Header("Settings")]
    [Tooltip("Key used to save the timestamp in PlayerPrefs.")]
    public const string SAVE_TIME_KEY = "LastSaveTime";

    [Tooltip("Key used to save the Room Name for team persistence.")]
    public const string SAVE_ROOM_KEY = "LastRoomName";

    // Variable to track the saved time
    private DateTime savedDateTime;

    void Start()
    {
        // 1. Load the saved time (if any)
        LoadSaveTime();

        // 2. Start the real-time update loop (Update every 1 second)
        InvokeRepeating(nameof(UpdateDateTimeDisplay), 1f, 1f);
    }

    void Update()
    {
        // Check for Escape key or a pause button to trigger the save logic
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SaveGameAndExit();
        }
    }

    /// <summary>
    /// Updates the TextMeshPro text with the current real-world time.
    /// </summary>
    private void UpdateDateTimeDisplay()
    {
        if (dateAndTimeText != null)
        {
            // Display current real time
            dateAndTimeText.text = System.DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }
    }

    /// <summary>
    /// Loads the saved timestamp from PlayerPrefs.
    /// </summary>
    private void LoadSaveTime()
    {
        if (PlayerPrefs.HasKey(SAVE_TIME_KEY))
        {
            // Retrieve the string representation of the time
            string timeString = PlayerPrefs.GetString(SAVE_TIME_KEY);

            // Convert it back to a DateTime object
            savedDateTime = DateTime.Parse(timeString);

            Debug.Log("Game Resumed from: " + savedDateTime.ToString("dd.MM.yyyy HH:mm:ss"));
        }
    }

    private string ToString(string v)
    {
        throw new NotImplementedException();
    }

    private static DateTime Parse(string timeString)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Saves the current time and exits the game (or returns to menu).
    /// Call this when completing a stage or clicking Exit.
    /// </summary>
    public void SaveGameAndExit()
    {
        // 1. Save the current timestamp
        string currentTimeString = System.DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        PlayerPrefs.SetString(SAVE_TIME_KEY, currentTimeString);
        PlayerPrefs.Save();

        Debug.Log("Game Saved at: " + currentTimeString);

        // 2. Handle Team Persistence (Room Name)
        // In PUN, if you leave a room, you leave the team.
        // To "remain the default team", we ensure we store the Room Name
        // so we can rejoin it automatically.
        if (PhotonNetwork.InRoom)
        {
            string currentRoomName = PhotonNetwork.CurrentRoom.Name;
            PlayerPrefs.SetString(SAVE_ROOM_KEY, currentRoomName);

            // Leave the room (this disconnects the team temporarily)
            PhotonNetwork.LeaveRoom();
        }
        else
        {
            // If not in a room, just load the menu scene
            LoadMenuScene();
        }
    }

    // --- PUN CALLBACKS ---

    public override void OnLeftRoom()
    {
        // Called after leaving the room. Now load the Menu.
        LoadMenuScene();
    }

    public override void OnJoinedRoom()
    {
        // Called when we successfully rejoin a room.
        Debug.Log("Rejoined Room: " + PhotonNetwork.CurrentRoom.Name);

        // Here you can re-assign the team if your game uses PhotonTeams
        // For example: PhotonNetwork.LocalPlayer.JoinTeam(mySavedTeam);
    }

    /// <summary>
    /// Helper to load the menu scene.
    /// </summary>
    private void LoadMenuScene()
    {
        // Assuming you have a scene named "MainMenu"
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    /// <summary>
    /// Call this when clicking a "Continue" (Folder Save) button in the Main Menu.
    /// It attempts to rejoin the last room.
    /// </summary>
    public void OnClickContinue()
    {
        if (PlayerPrefs.HasKey(SAVE_ROOM_KEY))
        {
            string roomName = PlayerPrefs.GetString(SAVE_ROOM_KEY);
            PhotonNetwork.JoinRoom(roomName);
        }
        else
        {
            Debug.LogWarning("No saved room found. Creating a new one.");
            PhotonNetwork.JoinOrCreateRoom("NewRoom", new RoomOptions { MaxPlayers = 4 }, null);
        }
    }
}