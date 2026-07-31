using UnityEngine;
using Photon.Pun; // Required for PUN

public class Yes : MonoBehaviour
{
    /// <summary>
    /// Called by the 'Yes' button in the Exit confirmation menu.
    /// Quits the application and disconnects from Photon.
    /// </summary>
    public void OnClickYesButton()
    {
        Debug.Log("User confirmed exit. Quitting game...");

        // 1. Disconnect from Photon Network
        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.Disconnect();
        }

        // 2. Quit the application
        // Note: Application.Quit() does not work in the Unity Editor.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}