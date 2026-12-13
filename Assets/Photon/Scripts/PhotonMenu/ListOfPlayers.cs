using UnityEngine;
using Photon.Realtime;
using Photon.Pun;
using TMPro;

public class ListOfPlayers : MonoBehaviourPunCallbacks
{
    [SerializeField] private GameObject StartGameButton;
    [SerializeField] private GameObject ChoseLevelButton;
    [SerializeField] private TMP_Text TeamName;

    public PlayerListItem playerListItemPrefab;

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log(newPlayer.NickName);
        Instantiate(playerListItemPrefab, transform).SetUp(newPlayer);
    }

    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        StartGameButton.SetActive(PhotonNetwork.IsMasterClient);
        ChoseLevelButton.SetActive(PhotonNetwork.IsMasterClient);
    }
    
    public void StartGame()
    {
        PhotonNetwork.LoadLevel("Stage 1");
        
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("joined the room");
        TeamName.text = PhotonNetwork.CurrentRoom.Name;

        Player[] players = PhotonNetwork.PlayerList;

        for (int i = 0; i < players.Length; i++)
        {
            Instantiate(playerListItemPrefab, transform).SetUp(players[i]);
        }

        StartGameButton.SetActive(PhotonNetwork.IsMasterClient);
        ChoseLevelButton.SetActive(PhotonNetwork.IsMasterClient);
    }
}
