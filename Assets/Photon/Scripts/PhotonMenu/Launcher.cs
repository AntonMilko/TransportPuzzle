using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using Photon.Realtime;
using TMPro;

public class Launcher : MonoBehaviourPunCallbacks
{
    [SerializeField] private TMP_Text StartMenutext;
    [SerializeField] private CurrentName currentName;
    [SerializeField] private byte maxPlayers = 5;
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private TMP_InputField roomNameInputField;
    [SerializeField] private TMP_Text errorText;
    [SerializeField] private TMP_Text roomNameText;
    [SerializeField] private Transform roomListContent;
    [SerializeField] private RoomListItem roomListItemPrefab;
    [SerializeField] private Transform playerListContent;
    [SerializeField] private GameObject playerListItemPrefab;
    [SerializeField] private GameObject StartGameButton;
    [SerializeField] private GameObject ChoseLevelButton;


    public static Launcher instance;

    private List<RoomListItem> rooms = new List<RoomListItem>();

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.NickName = "Player " + Random.Range(1000, 9999);
        StartMenutext.text = "Игрок с Nickname:" + PhotonNetwork.NickName + "\n Готов ли к предстоящим приключениям?";

        PhotonNetwork.ConnectUsingSettings();
        PhotonNetwork.GameVersion = "1";

    }

    public void CreateRoom()
    {
        RoomOptions roomOptions = new RoomOptions();
        roomOptions.MaxPlayers = maxPlayers;

        if (!string.IsNullOrEmpty(roomNameInputField.text))
        {
            PhotonNetwork.CreateRoom(roomNameInputField.text, roomOptions);
        }
        //roomOptions.IsVisible = false;
        //PhotonNetwork.JoinOrCreateRoom("asd", roomOptions, TypedLobby.Default);
        MenuManager.instance.OpenMenu("LoadingMenu");

        //currentName.NewTeamName();
    }


    public void JoinRoom(RoomInfo info)
    {
        PhotonNetwork.JoinRoom(info.Name);
        MenuManager.instance.OpenMenu("LoadingMenu");
        //currentName.NewTeamName();
    }

    public void LeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
        MenuManager.instance.OpenMenu("LoadingMenu");
    }
    public void StartGame()
    {
        PhotonNetwork.LoadLevel("Stage 1");
        
    }
    public override void OnCreatedRoom()
    {
        Debug.Log("OnCreatedRoom");
    }

    public override void OnJoinedRoom()
    {
        //Log("Joined the Room");
        MenuManager.instance.OpenMenu("RoomMenu");
        roomNameText.text = PhotonNetwork.CurrentRoom.Name;

        Player[] players = PhotonNetwork.PlayerList;

        foreach (Transform transf in playerListContent)
        {
            Destroy(transf.gameObject);
        }

        for (int i = 0; i < players.Length; i++)
        {
            Instantiate(playerListItemPrefab, playerListContent).GetComponent<PlayerListItem>().SetUp(players[i]);
        }

        StartGameButton.SetActive(PhotonNetwork.IsMasterClient);
        ChoseLevelButton.SetActive(PhotonNetwork.IsMasterClient);
        //PhotonNetwork.LoadLevel("game");
    }

    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        StartGameButton.SetActive(PhotonNetwork.IsMasterClient);
        ChoseLevelButton.SetActive(PhotonNetwork.IsMasterClient);
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Instantiate(playerListItemPrefab, playerListContent).GetComponent<PlayerListItem>().SetUp(newPlayer);
    }

    public override void OnJoinedLobby()
    {
        MenuManager.instance.OpenMenu("TitleMenu");
        Debug.Log("OnJoinedLoobby");
        PhotonNetwork.NickName = "Player " + Random.Range(1000, 9999);
    }

    public override void OnLeftRoom()
    {
        MenuManager.instance.OpenMenu("TitleMenu");
    }
    public override void OnConnectedToMaster()
    {
        Debug.Log("Connected to Master");
        PhotonNetwork.JoinLobby();
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        errorText.text = "Room creation failed" + message;
        MenuManager.instance.OpenMenu("ErrorMenu");
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        for (int i = 0; i < roomList.Count; i++)
        {
            if (roomList[i].RemovedFromList)
            {
                int index = -1;
                for (int j = 0; j < rooms.Count; j++)
                {
                    if (rooms[j]._info.Name == roomList[i].Name)
                    {
                        index = j;
                    }
                    if (index != -1)
                    {
                        Destroy(rooms[index].gameObject);
                        rooms.RemoveAt(index);
                    }
                }
            }
            else
            {
                RoomListItem roomListItem = Instantiate(roomListItemPrefab, roomListContent);
                if (roomListItem != null)
                {
                    roomListItem.SetUp(roomList[i]);
                    rooms.Add(roomListItem);
                }
            }
        }
    }

    public void QuitFromGame()
    {
        Application.Quit();
    }

    //public override void OnDisconnected(DisconnectCause cause)
    //{
    //   Debug.Log("Disconnected from Server for reason:"+cause.ToString());
    //}
}