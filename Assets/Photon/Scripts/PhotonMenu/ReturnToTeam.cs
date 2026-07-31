using UnityEngine;
using Photon.Pun; // Required for PUN

public class ReturnToTeam : MonoBehaviourPunCallbacks
{
    [Header("UI Panels")]
    [Tooltip("The Room Menu Panel (Lobby).")]
    public GameObject roomMenuPanel;

    /// <summary>
    /// Called by the 'Return' or 'Back' button in the Level Menu.
    /// Only works for the Master Client (Team Creator).
    /// </summary>
    public void OnClickReturnButton()
    {
        // Only the Master Client (Team Creator) can return to the room menu
        if (PhotonNetwork.IsMasterClient)
        {
            Debug.Log("Master Client returning to Room Menu.");
            ShowRoomMenu();
        }
        else
        {
            Debug.LogWarning("Only the Team Creator can return to the Room Menu.");
        }
    }

    /// <summary>
    /// Hides the Level Menu and shows the Room Menu.
    /// </summary>
    private void ShowRoomMenu()
    {
        if (roomMenuPanel != null)
        {
            roomMenuPanel.SetActive(true);
        }
    }
}