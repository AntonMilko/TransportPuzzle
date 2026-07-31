using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Photon.Pun;

public class CurrentName : MonoBehaviour
{
    public TMP_Text TeamName;
    public void NewTeamName()
    {
        TeamName.text = PhotonNetwork.CurrentRoom.Name;
    }
}
