using UnityEngine;
using Photon.Pun; // Required for PUN

public class Exit : MonoBehaviour
{
    [Header("UI Panels")]
    [Tooltip("The Exit Confirmation Menu Panel.")]
    public GameObject exitMenuPanel;

    void Start()
    {
        // Ensure the Exit Menu is hidden at start
        if (exitMenuPanel != null)
        {
            exitMenuPanel.SetActive(false);
        }
    }

    /// <summary>
    /// Called by the 'Exit' button.
    /// Hides the Main Menu and shows the Exit Confirmation Menu.
    /// </summary>
    public void OpenExitMenu()
    {
        if (exitMenuPanel != null)
        {
            exitMenuPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Called by a 'No' or 'Cancel' button in the Exit Menu.
    /// Hides the Exit Menu and shows the Main Menu.
    /// </summary>
    public void ResetExitMenuPanel()
    {
        if (exitMenuPanel != null)
        {
            exitMenuPanel.SetActive(false);
        }
    }

    /// <summary>
    /// Called by a 'Yes' button in the Exit Menu.
    /// Quits the application and disconnects from Photon.
    /// </summary>
    public void ConfirmExit()
    {
        Debug.Log("Exiting Application...");

        // Disconnect from Photon Network
        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.Disconnect();
        }

        // Quit the game
        // Note: Application.Quit() does not work in the Unity Editor.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}