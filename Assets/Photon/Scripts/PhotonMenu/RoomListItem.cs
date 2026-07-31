using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Photon.Realtime;

public class RoomListItem : MonoBehaviour
{
    [SerializeField] TMP_Text roomNameText;

    public RoomInfo _info;

    public void SetUp(RoomInfo info)
    {
        _info = info;
        roomNameText.text = info.Name;
    }

    public void OnClick()
    {
        Launcher.instance.JoinRoom(_info);
    }
}