using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement; // Required for Scene Management
using System; // Required for DateTime

public class Next2 : MonoBehaviourPunCallbacks
{
    [Header("Scene Settings")]
    [SerializeField]
    private string certificateSceneName = "Game completion certificate";

    [Header("UI References")]
    [SerializeField]
    private GameObject nextButton;
    [SerializeField]
    private GameObject endMenuPanel; // End Menu Panel when time ran out
    [SerializeField]
    private GameObject endMenuPanel2; // End Menu Panel when you assembled vehicle 6x6 scale but you already passed quiz
    [SerializeField]
    private GameObject dissapearedNextButton; // End Menu Panel when time ran out
    [SerializeField]
    private TimerDisplay timerScript;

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

    [Header("Settings")]
    [SerializeField]
    private bool syncOverNetwork = true;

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

    public Next2(string fILE_SAVE_NAME_KEY, string sAVE_COMPLETED_DATE_KEY)
    {
        SetFILE_SAVE_NAME_KEY(fILE_SAVE_NAME_KEY);
        SetSAVE_COMPLETED_DATE_KEY(sAVE_COMPLETED_DATE_KEY);
    }

    /// <summary>
    /// Called by the 'Next' button.
    /// Autosaves the current stage and loads the next level.
    /// </summary>
    public void OnClickNextButton()
    {
        // 1. Autosave: Record the current date and time
        string currentTimeString = System.DateTime.Now.ToString("yyyy.MM.dd HH:mm:ss");

        // 2. Retrieve the specific Folder Slot ID (e.g., "Slot1", "Slot2")
        // This links the save to the folder the user initially selected
        string currentSlot = PlayerPrefs.GetString(SAVE_SLOT_KEY, "DefaultSlot");

        // Save the timestamp under the specific slot key
        PlayerPrefs.SetString("Save_" + currentSlot, currentTimeString);

        // Write changes to disk
        PlayerPrefs.Save();

        Debug.Log("Autosaved completed stage to: " + currentSlot + " at " + currentTimeString);

        // 3. Load the next stage
        // Only the Master Client should control the scene loading
        if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.LoadLevel(certificateSceneName);
        }
    }

    /// <summary>
    /// Call this method when the time runs out.
    /// It hides the Next button so the player cannot proceed.
    /// </summary>
    public void OnTimeRanOut()
    {
        if (nextButton != null)
        {
            nextButton.SetActive(false);
        }

        Debug.Log("Time ran out. Next button hidden.");
    }

    /// <summary>
    /// Call this method to show the Next button again (e.g., if restarting).
    /// </summary>
    public void ShowNextButton()
    {
        if (nextButton != null)
        {
            nextButton.SetActive(true);
        }
    }
}