using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using System.Linq;

public class Construction : MonoBehaviourPunCallbacks
{
    public GameObject[] LevelGameObject;
    public GameObject PiecePrefab;

    private string activeScene;
    [SerializeField] private Transform SpawnPoint;

    void Start()
    {
        activeScene = SceneManager.GetActiveScene().name;

        if (PhotonNetwork.InRoom)
        {
            SceneConstruction();
        }
        else
        {
            StartCoroutine(WaitForPhotonRoom());
        }
    }

    IEnumerator WaitForPhotonRoom()
    {
        while (!PhotonNetwork.InRoom)
        {
            yield return null;
        }

        SceneConstruction();
    }

    void SceneConstruction()
    {
        Debug.Log($"Starting scene construction for '{activeScene}'");

        Sprite[] sprites = Resources.LoadAll<Sprite>("Spare parts/" + activeScene);
        if (sprites == null || sprites.Length == 0)
        {
            Debug.LogError("❌ Sprites not found in Resources/Spare parts/" + activeScene);
            return;
        }



        for (int i = 0; i < LevelGameObject.Length && i < sprites.Length; i++)
        {
            // Назначаем спрайт целевому объекту
            SpriteRenderer targetRenderer = LevelGameObject[i].GetComponent<SpriteRenderer>();
            targetRenderer.sprite = sprites.First(S => S.name == "piece_" + i);

            // Спавним префаб
            GameObject obj = PhotonNetwork.Instantiate("Piece", SpawnPoint.position, Quaternion.identity);

            if (obj == null)
            {
                Debug.LogError("❌ Could not instantiate Piece.");
                return;
            }

            // Назначаем спрайт, масштаб, родителя
            obj.GetComponent<SpriteRenderer>().sprite = sprites[i];

            // ВАЖНО: переносим в нужного родителя после Photon.Instantiate
            obj.transform.SetParent(SpawnPoint); // делаем дочерним объектом "Spare parts"
            obj.transform.localScale = LevelGameObject[0].transform.localScale; // сбрасываем масштаб
        }
    }
}