using UnityEngine;
using Photon.Pun; // Required for PUN

public class TeleportToEndMenu : MonoBehaviourPun
{
    [Header("UI References")]
    [Tooltip("Assign the End Menu Panel (GameObject) here.")]
    public GameObject endMenuPanel;

    void Start()
    {
        // Ensure the menu is hidden at the start of the game
        if (endMenuPanel != null)
        {
            endMenuPanel.SetActive(false);
        }
    }

    /// <summary>
    /// Call this method to activate the End Menu Panel for everyone.
    /// </summary>
    public void ShowEndMenu()
    {
        // Use an RPC to ensure the menu appears on all clients
        photonView.RPC("RpcShowEndMenu", RpcTarget.All);
    }

    /// <summary>
    /// RPC to activate the menu and unlock the cursor.
    /// </summary>
    [PunRPC]
    private void RpcShowEndMenu()
    {
        if (endMenuPanel != null)
        {
            endMenuPanel.SetActive(true);
        }

        Debug.Log("End Menu Activated.");
    }

    /// <summary>
    /// Call this to restart the game (hide menu).
    /// </summary>
    public void RestartGame()
    {
        photonView.RPC("RpcRestartGame", RpcTarget.All);
    }

    /// <summary>
    /// RPC to hide the menu and lock the cursor.
    /// </summary>
    [PunRPC]
    private void RpcRestartGame()
    {
        if (endMenuPanel != null)
        {
            endMenuPanel.SetActive(false);
        }

        Debug.Log("Game Restarted (Menu Hidden).");
    }

    // Optional: Leave the room completely
    public void LeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }
}