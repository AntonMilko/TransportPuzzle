using UnityEngine;

public class FindTeam : MonoBehaviour
{
    [Header("UI Panels")]
    [Tooltip("The Join Room Menu Panel (Search/List rooms).")]
    public GameObject joinRoomMenuPanel;

    /// <summary>
    /// Called by the 'Find Team' button.
    /// Hides the Create/Join Menu and shows the Join Room Menu.
    /// </summary>
    public void OnClickFindTeamButton()
    {
        if (joinRoomMenuPanel != null)
        {
            joinRoomMenuPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Called by a 'Back' button in the Join Room Menu.
    /// Hides the Join Room Menu and shows the Create/Join Menu.
    /// </summary>
    public void ResetJoinRoomMenuPanel()
    {
        if (joinRoomMenuPanel != null)
        {
            joinRoomMenuPanel.SetActive(false);
        }
    }
}