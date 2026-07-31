using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameIsBegining : MonoBehaviourPunCallbacks
{
    [Header("Panels")]
    [Tooltip("The 'Folders Save' Panel (Select Save/Load slots).")]
    public GameObject foldersSavePanel;

    void Start()
    {
        // Ensure we start with the Main Menu visible and Folders Save hidden
        if (foldersSavePanel != null) foldersSavePanel.SetActive(false);
    }

    /// <summary>
    /// Called by the 'Game' button in the Main Menu.
    /// Shows the Folders Save panel.
    /// </summary>
    public void OnClickGameButton()
    {
        // Show Folders Save Panel
        if (foldersSavePanel != null)
        {
            foldersSavePanel.SetActive(true);
        }
    }

    /// <summary>
    /// Resets the UI back to the Main Menu (Hides Folders Save).
    /// </summary>
    public void ResetFoldersSavePanel()
    {
        // Hide Folders Save Panel
        if (foldersSavePanel != null)
        {
            foldersSavePanel.SetActive(false);
        }
    }

    /// <summary>
    /// Called when a save slot is selected. Connects to PUN and loads the Game Scene.
    /// </summary>
    public void OnSelectSaveSlot()
    {
        Debug.Log("Save Slot Selected. Connecting to Photon...");

        // Connect to Photon Master Server
        if (!PhotonNetwork.IsConnected)
        {
            PhotonNetwork.ConnectUsingSettings();
        }
        else
        {
            // If already connected, just join the game
            OnConnectedToMaster();
        }
    }

    // --- PUN CALLBACKS ---
}