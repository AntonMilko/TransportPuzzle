using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using Photon.Realtime;
using TMPro;

public class Launcher : MonoBehaviourPunCallbacks
{

    public static Launcher instance;

    private List<RoomListItem> rooms = new List<RoomListItem>();

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        PhotonNetwork.AutomaticallySyncScene = true;

        PhotonNetwork.ConnectUsingSettings();
        PhotonNetwork.GameVersion = "1";

    }

    public void JoinRoom(RoomInfo info)
    {
        PhotonNetwork.JoinRoom(info.Name);
        //currentName.NewTeamName();
    }

    public void LeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    // public override void OnJoinedLobby()
    // {
    //     Debug.Log("OnJoinedLoobby");
    //     PhotonNetwork.NickName = "Player " + Random.Range(1000, 9999);
    // }

    // public override void OnConnectedToMaster()
    // {
    //     Debug.Log("Connected to Master");
    //     PhotonNetwork.JoinLobby();
    // }

    // public override void OnRoomListUpdate(List<RoomInfo> roomList)
    // {
    //     for (int i = 0; i < roomList.Count; i++)
    //     {
    //         if (roomList[i].RemovedFromList)
    //         {
    //             int index = -1;
    //             for (int j = 0; j < rooms.Count; j++)
    //             {
    //                 if (rooms[j]._info.Name == roomList[i].Name)
    //                 {
    //                     index = j;
    //                 }
    //                 if (index != -1)
    //                 {
    //                     Destroy(rooms[index].gameObject);
    //                     rooms.RemoveAt(index);
    //                 }
    //             }
    //         }
    //         else
    //         {
    //             RoomListItem roomListItem = Instantiate(roomListItemPrefab, roomListContent);
    //             if (roomListItem != null)
    //             {
    //                 roomListItem.SetUp(roomList[i]);
    //                 rooms.Add(roomListItem);
    //             }
    //         }
    //     }
    // }
}