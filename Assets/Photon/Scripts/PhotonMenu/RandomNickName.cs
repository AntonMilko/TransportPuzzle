using UnityEngine;
using Photon.Pun; // Required for PhotonNetwork

public class RandomNickName : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("If checked, a new name is generated every time the game starts (ignoring save).")]
    public bool forceNewNameEveryTime = false;

    // The key used to save the name in PlayerPrefs
    private const string PLAYER_NICKNAME_KEY = "PlayerSavedNickname";
    public static int[] _nickName = new int[0];

    void Start()
    {
        SetPlayerNickname();
    }

    void SetPlayerNickname()
    {
        string nickname;

        // 1. Check if we should load an existing name or generate a new one
        if (PlayerPrefs.HasKey(PLAYER_NICKNAME_KEY) && !forceNewNameEveryTime)
        {
            // Load the existing nickname
            nickname = PlayerPrefs.GetString(PLAYER_NICKNAME_KEY);
            Debug.Log("Loaded existing Nickname: " + nickname);
        }
        else
        {
            // Generate a new random 6-digit number
            int randomID = Random.Range(0, 999999);

            // Convert to string and pad with zeros to ensure 6 digits (e.g., 5 becomes "000005")
            nickname = randomID.ToString("D6");

            // Save it to PlayerPrefs so it persists
            PlayerPrefs.SetString(PLAYER_NICKNAME_KEY, nickname);
            PlayerPrefs.Save(); // Ensure data is written immediately

            Debug.Log("Generated new Nickname: " + nickname);
        }

        // 2. Apply the nickname to Photon Network
        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.NickName = nickname;
        }
        else
        {
            // If not connected yet, set the local property so it's used when we connect
            PhotonNetwork.LocalPlayer.NickName = nickname;
        }
    }

    // Optional: Call this from a UI button to manually reset the name
    public void ResetNickname()
    {
        PlayerPrefs.DeleteKey(PLAYER_NICKNAME_KEY);
        SetPlayerNickname();
    }
}