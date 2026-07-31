using UnityEngine;

public class No : MonoBehaviour
{
    [Header("UI Panels")]
    [Tooltip("The Main Menu Panel.")]
    public GameObject mainMenuPanel;

    /// <summary>
    /// Called by the 'No' button in the Exit menu.
    /// Hides the Exit menu and shows the Main Menu.
    /// </summary>
    public void OnClickNoButton()
    {
        // Show the Main Menu
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
    }
}