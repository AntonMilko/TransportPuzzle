using UnityEngine;
using Photon.Pun; // Required for PUN
using Photon.Realtime; // Required for RoomOptions

public class FolderSave : MonoBehaviourPunCallbacks
{
    [Header("UI Panels")]
    [Tooltip("The Folders Save Panel (Save/Load slots).")]
    public GameObject foldersSavePanel;

    [Tooltip("The Create (Join) Room Menu Panel.")]
    public GameObject createJoinRoomMenuPanel;

    [Header("Settings")]
    [Tooltip("Key used to save the Room Name in PlayerPrefs.")]
    public string SAVE_ROOM_KEY = "LastRoomName";

    /// <summary>
    /// Called by the 'Folder Save' button (or a 'Play' button inside it).
    /// Hides the Save Panel and shows the Create Room Menu.
    /// </summary>
    public void OnClickFolderSaveButton()
    {
        // 1. Handle UI Navigation
        if (foldersSavePanel != null)
        {
            foldersSavePanel.SetActive(false);
        }

        if (createJoinRoomMenuPanel != null)
        {
            createJoinRoomMenuPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Called by a 'Back' button in the Create Room Menu.
    /// Hides the Create Room Menu and shows the Folders Save Panel.
    /// </summary>
    public void ResetCreateJoinMenuPanel()
    {
        if (createJoinRoomMenuPanel != null)
        {
            createJoinRoomMenuPanel.SetActive(false);
        }

        if (foldersSavePanel != null)
        {
            foldersSavePanel.SetActive(true);
        }
    }

    /// <summary>
    /// Call this method to attempt to reconnect to the last saved team/room.
    /// This fulfills the "Continue where you left off" requirement.
    /// </summary>
    public void OnClickContinue()
    {
        // Check if we have a saved room name
        if (PlayerPrefs.HasKey(SAVE_ROOM_KEY))
        {
            string savedRoomName = PlayerPrefs.GetString(SAVE_ROOM_KEY);
            Debug.Log("Found saved team: " + savedRoomName + ". Attempting to join...");

            // Attempt to join the saved room
            PhotonNetwork.JoinRoom(savedRoomName);
        }
        else
        {
            Debug.LogWarning("No saved team found. Starting fresh.");
            // If no save exists, you might want to just show the menu or create a random room
            // For now, we just ensure the UI is on the Create/Join menu
            OnClickFolderSaveButton();
        }
    }

    // --- PUN CALLBACKS ---

    public override void OnJoinedRoom()
    {
        Debug.Log("Successfully rejoined team: " + PhotonNetwork.CurrentRoom.Name);

        // Since we successfully joined, we should load the game scene
        // PhotonNetwork.LoadLevel("GameScene");
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Failed to rejoin team: " + message +
                       "\nThe team might no longer exist. Returning to menu.");

        // If the room doesn't exist anymore, go back to the menu UI
        ResetCreateJoinMenuPanel();
    }
}