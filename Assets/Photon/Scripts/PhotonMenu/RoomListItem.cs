using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Photon.Realtime;
using Photon.Pun;

public class RoomListItem : MonoBehaviour
{
    [SerializeField] TMP_Text roomNameText;

    public RoomInfo _info;

    private ListOfTeams list;

    public void SetUp(RoomInfo info, ListOfTeams _list)
    {
        _info = info;
        roomNameText.text = info.Name;
        list = _list;
    }

    public void OnClick()
    {
        list.OnClickTeamName(_info.Name);
    }
}