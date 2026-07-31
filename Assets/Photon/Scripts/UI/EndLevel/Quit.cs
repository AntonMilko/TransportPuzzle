using UnityEngine;
using Photon.Pun; // Required for PUN
using UnityEngine.SceneManagement; // Required for Scene Management
using System; // Required for DateTime

public class Quit : MonoBehaviourPunCallbacks
{
    [Header("Scene Settings")]
    [SerializeField]
    private string mainMenuSceneName = "StartMenu";
    [SerializeField]
    private string levelMenuTitleName = "LevelMenu";

    [Header("UI Settings")]
    [SerializeField]
    private GameObject exitButton;

    [Header("Settings")]
    [SerializeField]
    private bool goToLevelMenuInstead = true;
    [SerializeField]
    private bool syncOverNetwork = true;

    [Header("Save Settings")]
    [SerializeField]
    private string SAVE_SLOT_KEY = "SelectedSaveSlot";
    [SerializeField]
    private string SAVE_DATE_KEY = "SaveDate";
    [SerializeField]
    private string SAVE_TIME_KEY = "SaveTime";
    [SerializeField]
    private string SAVE_COMPLETED_KEY = "SaveCompleted";
    [SerializeField]
    private string SAVE_COMPLETED_TIME_KEY = "SaveCompletedTime";
    [SerializeField]
    private string SAVE_COMPLETED_DATE_KEY = "SaveCompletedDate";
    [SerializeField]
    private string SAVE_COMPLETED_LEVEL_KEY = "SaveCompletedLevel";
    [SerializeField]
    private string FILE_SAVE_NAME_KEY = "Τΰιλ {number}";

    public bool SyncOverNetwork { get => syncOverNetwork; set => syncOverNetwork = value; }

    public string GetFILE_SAVE_NAME_KEY()
    {
        return FILE_SAVE_NAME_KEY;
    }

    public void SetFILE_SAVE_NAME_KEY(string value)
    {
        FILE_SAVE_NAME_KEY = value;
    }

    public string GetSAVE_TIME_KEY()
    {
        return SAVE_TIME_KEY;
    }

    public void SetSAVE_TIME_KEY(string value)
    {
        SAVE_TIME_KEY = value;
    }

    public string GetSAVE_DATE_KEY()
    {
        return SAVE_DATE_KEY;
    }

    public void SetSAVE_DATE_KEY(string value)
    {
        SAVE_DATE_KEY = value;
    }

    public string GetSAVE_COMPLETED_KEY()
    {
        return SAVE_COMPLETED_KEY;
    }

    public void SetSAVE_COMPLETED_KEY(string value)
    {
        SAVE_COMPLETED_KEY = value;
    }

    public string GetSAVE_COMPLETED_TIME_KEY()
    {
        return SAVE_COMPLETED_TIME_KEY;
    }

    public void SetSAVE_COMPLETED_TIME_KEY(string value)
    {
        SAVE_COMPLETED_TIME_KEY = value;
    }

    public string GetSAVE_COMPLETED_LEVEL_KEY()
    {
        return SAVE_COMPLETED_LEVEL_KEY;
    }

    public void SetSAVE_COMPLETED_LEVEL_KEY(string value)
    {
        SAVE_COMPLETED_LEVEL_KEY = value;
    }

    public string GetSAVE_COMPLETED_DATE_KEY()
    {
        return SAVE_COMPLETED_DATE_KEY;
    }

    public void SetSAVE_COMPLETED_DATE_KEY(string value)
    {
        SAVE_COMPLETED_DATE_KEY = value;
    }

    public Quit(string fILE_SAVE_NAME_KEY, string sAVE_COMPLETED_DATE_KEY)
    {
        SetFILE_SAVE_NAME_KEY(fILE_SAVE_NAME_KEY);
        SetSAVE_COMPLETED_DATE_KEY(sAVE_COMPLETED_DATE_KEY);
    }

    /// <summary>
    /// Called by the 'Quit' button.
    /// Autosaves the current stage and leaves the room.
    /// </summary>
    public void OnClickQuitButton()
    {
        // 1. Autosave: Record the current date and time
        string currentTimeString = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        // 2. Retrieve the specific Folder Slot ID (e.g., "Slot1", "Slot2")
        // This links the save to the folder the user initially selected
        string currentSlot = PlayerPrefs.GetString(SAVE_SLOT_KEY, "DefaultSlot");

        // Save the timestamp under the specific slot key
        PlayerPrefs.SetString("Save_" + currentSlot, currentTimeString);

        // Write changes to disk
        PlayerPrefs.Save();

        Debug.Log("Autosaved completed stage to: " + currentSlot + " at " + currentTimeString);

        // 3. Leave the Photon Room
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