using UnityEngine;
using Photon.Pun; // Required for PUN
using UnityEngine.SceneManagement; // Required for scene management

public class ExitToMainMenu : MonoBehaviourPunCallbacks
{
    [Header("Scene Settings")]
    [SerializeField]
    private string mainMenuSceneName = "MainMenu";

    [SerializeField]
    private string levelMenuTitleName = "LevelMenu";

    [Header("UI Settings")]
    [SerializeField]
    private GameObject ExitToMainMenuButton;

    [Header("Settings")]
    [SerializeField]
    private bool goToLevelMenuInstead = true;
    [SerializeField]
    private bool syncOverNetwork = true;

    public bool SyncOverNetwork { get => syncOverNetwork; set => syncOverNetwork = value; }

    /// <summary>
    /// Called by the 'Exit to Main Menu' button.
    /// Leaves the room and loads the appropriate menu.
    /// </summary>
    public void OnClickExitButton()
    {
        // 1. Leave the Photon Room
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }
        else
        {
            // If not in a room, just load the scene immediately
            LoadTargetScene();
        }
    }

    // --- PUN CALLBACKS ---

    public override void OnLeftRoom()
    {
        // Called after successfully leaving the room.
        // Now we load the scene.
        LoadTargetScene();
    }

    // --- HELPER FUNCTIONS ---

    private void LoadTargetScene()
    {
        string sceneToLoad = "";

        // Decide which title to load based on the boolean setting
        if (goToLevelMenuInstead)
        {
            sceneToLoad = levelMenuTitleName;
            Debug.Log("Returning to Level Menu...");
        }
        else
        {
            sceneToLoad = mainMenuSceneName;
            Debug.Log("Returning to Main Menu...");
        }

        // Load the scene
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogError("Target scene name is empty!");
        }
    }
}