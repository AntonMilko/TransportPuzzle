using UnityEngine;
using Photon.Pun; // Required for PUN

public class ChoseLevel : MonoBehaviourPunCallbacks
{
    [Header("UI Panels")]
    [Tooltip("The Level Selection Menu Panel.")]
    public GameObject levelMenuPanel;

    /// <summary>
    /// Called by the 'Select Level' button in the Create Room menu.
    /// Only works for the Master Client.
    /// </summary>
    public void OnClickSelectLevelButton()
    {
        // Only the Master Client (Team Creator) can select the level
        if (PhotonNetwork.IsMasterClient)
        {
            Debug.Log("Master Client opening Level Menu.");
            ShowLevelMenu();
        }
        else
        {
            Debug.LogWarning("Only the Team Creator can choose the level.");
        }
    }

    /// <summary>
    /// Hides the Create Room panel and shows the Level Menu.
    /// </summary>
    private void ShowLevelMenu()
    {
        if (levelMenuPanel != null)
        {
            levelMenuPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Called by a 'Back' button in the Level Menu.
    /// Hides the Level Menu and shows the Create Room Menu.
    /// </summary>
    public void OnClickBackButton()
    {
        if (levelMenuPanel != null)
        {
            levelMenuPanel.SetActive(false);
        }
    }
}