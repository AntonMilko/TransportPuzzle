using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;

public class Construction : MonoBehaviourPunCallbacks
{
    public GameObject[] LevelGameObject;
    public GameObject PiecePrefab;

    private string activeScene;
    private Vector3 OriginalScale;
    private Transform SpawnPoint;

    void Start()
    {
        activeScene = SceneManager.GetActiveScene().name;
        OriginalScale = LevelGameObject[0].transform.localScale;

        SpawnPoint = GameObject.Find("Spare parts")?.transform;

        if (SpawnPoint == null)
        {
            Debug.LogError("❌ Object 'Spare parts' not found in the scene. Please check naming.");
            return;
        }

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
        Sprite[] sprites = Resources.LoadAll<Sprite>("Spare parts/" + activeScene);
        if (sprites == null || sprites.Length == 0)
        {
            Debug.LogError("❌ Sprites not found in Resources/Spare parts/" + activeScene);
            return;
        }

        Debug.Log($"✅ Loaded {sprites.Length} sprites for scene '{activeScene}'");

        Array.Sort(sprites, (a, b) =>
        {
            int numA = int.Parse(a.name.Split('_')[1]);
            int numB = int.Parse(b.name.Split('_')[1]);
            return numA.CompareTo(numB);
        });

        for (int i = 0; i < LevelGameObject.Length && i < sprites.Length; i++)
        {
            // Назначаем спрайт целевому объекту
            SpriteRenderer targetRenderer = LevelGameObject[i].GetComponent<SpriteRenderer>();
            targetRenderer.sprite = sprites[i];
            LevelGameObject[i].transform.localScale = OriginalScale;

            // Спавним префаб
            GameObject obj = PhotonNetwork.Instantiate("PiecePrefab", SpawnPoint.position, Quaternion.identity);

            if (obj == null)
            {
                Debug.LogError("❌ Could not instantiate PiecePrefab.");
                return;
            }

            // Назначаем спрайт, масштаб, родителя
            obj.GetComponent<SpriteRenderer>().sprite = sprites[i];
            obj.transform.localScale = OriginalScale; // исправляем размер

            // ВАЖНО: переносим в нужного родителя после Photon.Instantiate
            obj.transform.SetParent(SpawnPoint); // делаем дочерним объектом "Spare parts"
        }
    }

}
