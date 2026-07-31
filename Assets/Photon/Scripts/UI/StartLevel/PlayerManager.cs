using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using System.IO;
using UnityEngine.UIElements;

public class PlayerManager : MonoBehaviour
{
    private GameObject Player;
    private PhotonView _photonView;

    private void Start()
    {
        _photonView = GetComponent<PhotonView>();
        if (_photonView.IsMine)
        {
            CreateController();
        }
    }

    private void CreateController()
    {
        Player = PhotonNetwork.Instantiate("PlayerPrefab", new Vector3 (79f, 38f, 0f), Quaternion.identity);
    }
}
