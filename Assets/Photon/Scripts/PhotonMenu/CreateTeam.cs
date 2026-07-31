using UnityEngine;

public class CreateTeam : MonoBehaviour
{
    [Header("UI Panels")]
    [Tooltip("The Create Room Menu Panel (Name your team).")]
    public GameObject createRoomMenuPanel;

    /// <summary>
    /// Called by the 'Create Team' button.
    /// Hides the Create/Join Menu and shows the Create Room Menu.
    /// </summary>
    public void OnClickCreateTeamButton()
    {
        if (createRoomMenuPanel != null)
        {
            createRoomMenuPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Called by a 'Back' button in the Create Room Menu.
    /// Hides the Create Room Menu and shows the Create/Join Menu.
    /// </summary>
    public void ResetCreateRoomMenuPanel()
    {
        if (createRoomMenuPanel != null)
        {
            createRoomMenuPanel.SetActive(false);
        }
    }
}