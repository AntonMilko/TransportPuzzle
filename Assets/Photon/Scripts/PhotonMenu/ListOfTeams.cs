using System.Collections.Generic;
using UnityEngine;
using Photon.Pun; // Required for PUN
using Photon.Realtime; // Required for Room Info
using TMPro; // Required for TextMeshPro
using UnityEngine.UI;

public class ListOfTeams : MonoBehaviourPunCallbacks
{
    [Tooltip("The prefab for a single team button. Must have a TextMeshProUGUI component.")]
    public RoomListItem teamButtonPrefab;

    [Tooltip("The GameObject creating the room.")]
    [SerializeField] GameObject joinRoomMenu;

    [Tooltip("The GameObject the room menu.")]
    [SerializeField] GameObject roomMenu;

    void Start()
    {
        PhotonNetwork.JoinLobby();
    }

    // Called by PUN when the list of rooms changes (updated, added, removed)
    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        Debug.Log("Room list updated");
        ClearRoomList();

        foreach (RoomInfo room in roomList)
        {
            if (room.RemovedFromList || !room.IsOpen || !room.IsVisible)
                continue;

            Instantiate(teamButtonPrefab, transform).SetUp(room, this);
        }
    }

    /// <summary>
    /// Clears the current list of buttons from the UI.
    /// </summary>
    private void ClearRoomList()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    /// <summary>
    /// Called when a team name button is clicked.
    /// Attempts to join the selected room.
    /// </summary>
    public void OnClickTeamName(string roomName)
    {
        Debug.Log("Attempting to join team: " + roomName);
        PhotonNetwork.JoinRoom(roomName);
        joinRoomMenu.SetActive(false);
        roomMenu.SetActive(true);
    }
}