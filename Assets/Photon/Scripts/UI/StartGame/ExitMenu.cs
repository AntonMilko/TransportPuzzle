using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.SceneManagement;

public class ExitMenu : MonoBehaviourPunCallbacks
{
    public void OnExitButtonClicked()
    {
        if (!PhotonNetwork.IsConnected)
        {
            SceneManager.LoadScene("MainMenu");
            return;
        }

        int playersLeft = PhotonNetwork.PlayerList.Length;

        if (playersLeft <= 1)
        {
            LeaveRoomAndGoToMainMenu();
        }
        else
        {
            PhotonNetwork.LeaveRoom();
        }
    }

    public void OnCancelButtonClicked()
    {
        gameObject.SetActive(false);
    }

    private void LeaveRoomAndGoToMainMenu()
    {
        PhotonNetwork.LeaveRoom();
        SceneManager.LoadScene("MainMenu");
    }

    public override void OnLeftRoom()
    {
        base.OnLeftRoom();
        SceneManager.LoadScene("MainMenu");
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        base.OnPlayerLeftRoom(otherPlayer);
        Debug.Log($"Игрок {otherPlayer.NickName} покинул комнату. Осталось: {PhotonNetwork.PlayerList.Length}");
    }
}