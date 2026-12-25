using UnityEngine;
using Photon.Realtime;
using Photon.Pun;
using TMPro;

public class PlayerListItem : MonoBehaviourPunCallbacks
{
    [SerializeField] private TMP_Text playerNameText;
    private int playerActorNumber;
    private bool isInitialized = false;

    public void SetUp(Player _player)
    {
        playerActorNumber = _player.ActorNumber;
        playerNameText.text = _player.NickName;
        isInitialized = true;
        Debug.Log($"[PlayerListItem] Создан для: {_player.NickName} (Actor: {playerActorNumber})");
    }

    private void Update()
    {
        if (!isInitialized) return;

        if (!PhotonNetwork.InRoom || PhotonNetwork.CurrentRoom == null)
        {
            Debug.Log($"[PlayerListItem] Мы вышли из комнаты. Удаляю плашку {playerNameText.text}");
            Destroy(gameObject);
            return;
        }

        Player targetPlayer = PhotonNetwork.CurrentRoom.GetPlayer(playerActorNumber);

        if (targetPlayer == null || targetPlayer.IsInactive)
        {
            Debug.Log($"[PlayerListItem] Игрок {playerNameText.text} покинул комнату. Удаляю плашку.");
            Destroy(gameObject);
        }
    }

    public void LeaveRoomButton()
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }
    }
}