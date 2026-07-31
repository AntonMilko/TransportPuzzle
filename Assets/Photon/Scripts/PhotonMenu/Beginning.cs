using UnityEngine;
using Photon.Pun; // Required for PUN
using Photon.Realtime; // Required for Room Info

public class Beginning : MonoBehaviourPunCallbacks
{
    [Header("Scene Settings")]
    [Tooltip("The name of the scene to load (e.g., 'Stage1').")]
    public string stage1SceneName = "Stage1";

    [Header("Settings")]
    [Tooltip("If true, the room is closed when starting the game.")]
    public bool closeRoomOnStart = true;

    /// <summary>
    /// Called by the 'Beginning' button.
    /// Loads the game scene for all players in the room.
    /// </summary>
    public void OnClickBeginningButton()
    {
        // Only the Master Client (Host) should start the game to ensure sync
        if (PhotonNetwork.IsMasterClient)
        {
            Debug.Log("Master Client starting game...");

            // Optional: Close the room so no one else joins while the game loads
            if (closeRoomOnStart && PhotonNetwork.CurrentRoom != null)
            {
                PhotonNetwork.CurrentRoom.IsOpen = false;
                PhotonNetwork.CurrentRoom.IsVisible = false;
            }

            // Load the scene for everyone in the room
            PhotonNetwork.LoadLevel(stage1SceneName);
        }
        else
        {
            Debug.LogWarning("Only the Master Client can start the game.");
        }
    }
}