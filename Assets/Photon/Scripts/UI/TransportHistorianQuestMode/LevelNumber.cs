using UnityEngine;
using Photon.Pun; // Required for PUN
using TMPro;      // Required for TextMeshPro

public class LevelNumber : MonoBehaviourPunCallbacks
{
    [Header("Stats")]
    [Tooltip("The current competence level of the player.")]
    public float currentLevel = 1f;

    [Header("UI References")]
    [Tooltip("Assign the TextMeshPro - Text (UI) element here.")]
    public TextMeshProUGUI levelText;

    public static float _resultLevelTitle;

    public static float resultLevel;

    void Start()
    {
        // Initialize the display
        UpdateLevelDisplay();
    }

    /// <summary>
    /// Call this method when a set of 3 questions is finished.
    /// This method is an RPC, so it can be called by the Master Client or the local player.
    /// </summary>
    /// <param name="correctAnswersCount">How many questions were answered correctly (0, 1, 2, or 3).</param>
    [PunRPC]
    public void ProcessQuestionResults(int correctAnswersCount)
    {
        float changeAmount = 0f;

        // Logic based on the number of correct answers out of 3
        switch (correctAnswersCount)
        {
            case 3: // All Correct
                changeAmount = 1f;
                Debug.Log("Perfect! Level +1");
                break;
            case 2: // 2 Correct
                changeAmount = 0.5f;
                Debug.Log("Super! Level +0.5");
                break;
            case 1: // 1 Correct
                changeAmount = 0f;
                Debug.Log("Excelent. Level unchanged.");
                break;
            case 0: // None Correct
                changeAmount = -1f;
                Debug.Log("It's OK. Level -1");
                break;
            default:
                Debug.LogWarning("Invalid answer count: " + correctAnswersCount);
                return;
        }

        // Apply the change
        UpdateLevel(changeAmount);
    }

    /// <summary>
    /// Updates the level and syncs it across the network.
    /// </summary>
    /// <param name="amount">The amount to add to the level.</param>
    public void UpdateLevel(float amount)
    {
        // Only the owner of this object should calculate the new level
        if (photonView.IsMine)
        {
            currentLevel += amount;

            // Sync the new level to everyone else
            photonView.RPC("RpcSyncLevel", RpcTarget.All, currentLevel);
        }
    }

    public static void UpdateTotalLevelTitle()
    {
        // Update the level based on the resultLevel
        if (_resultLevelTitle >= 25)
        {
            // When the _resultLevelTitle = 25, set resultLevel to 25
            resultLevel = 25f;
        }
        else if (_resultLevelTitle >= 19)
        {
            // When the _resultLevelTitle is between 19 and 24, set resultLevel to 19
            resultLevel = 19f;
        }
        else if (_resultLevelTitle >= 13)
        {
            // When the _resultLevelTitle is between 13 and 18, set resultLevel to 13
            resultLevel = 13f;
        }
        else if (_resultLevelTitle >= 7)
        {
            // When the _resultLevelTitle is between 7 and 12, set resultLevel to 7
            resultLevel = 7f;
        }
        else if (_resultLevelTitle <= -23)
        {
            // When the _resultLevelTitle = -23, set resultLevel to -23
            resultLevel = -23f;
        }
        else if (_resultLevelTitle <= -17)
        {
            // When the _resultLevelTitle is between -22 and -17, set resultLevel to -17
            resultLevel = -17f;
        }
        else if (_resultLevelTitle <= -11)
        {
            // When the _resultLevelTitle is between -16 and -11, set resultLevel to -11
            resultLevel = -11f;
        }
        else if (_resultLevelTitle <= -5)
        {
            // When the _resultLevelTitle is between -10 and -5, set resultLevel to -5
            resultLevel = -5f;
        }
        else
        {
            // When the _resultLevelTitle is between -4 and 6, set resultLevel to 1
            resultLevel = 1f;
        }
    }

    /// <summary>
    /// RPC to update the level variable on all clients.
    /// </summary>
    [PunRPC]
    private void RpcSyncLevel(float newLevel)
    {
        currentLevel = newLevel;
        UpdateLevelDisplay();
    }

    /// <summary>
    /// Updates the TextMeshPro text element.
    /// </summary>
    private void UpdateLevelDisplay()
    {
        if (levelText != null)
        {
            // Display with 1 decimal place (e.g., "Level: 1.5")
            levelText.text = "Level: " + currentLevel.ToString("F1");
        }
    }
}