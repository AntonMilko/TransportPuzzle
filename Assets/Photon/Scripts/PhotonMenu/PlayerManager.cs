using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerController playerPrefab;
    [SerializeField] private List <Color> playerColors;
    public static List <Color> PlayerColors;
    public static List <int> colorNumbers = new List<int>();

    void Start()
    {
        for (int i = 0; i < playerColors.Count; i++)
        {
            colorNumbers.Add(i);
        }

        PlayerColors = playerColors;
        PlayerController player = PhotonNetwork.Instantiate(playerPrefab.name, transform.position, transform.rotation).GetComponent<PlayerController>();
        player.SetUp(PhotonNetwork.LocalPlayer.NickName, Random.Range(0, colorNumbers.Count));
    }
}