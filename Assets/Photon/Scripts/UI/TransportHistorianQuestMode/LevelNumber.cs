using UnityEngine;
using Photon.Pun; // Required for PUN
using TMPro;      // Required for TextMeshPro

public class LevelNumber : MonoBehaviourPun
{
    [Header("Stats")]
    [Tooltip("The current competence level of the player.")]
    public float currentLevel = 1f;

    [Header("UI References")]
    [Tooltip("Assign the TextMeshPro - Text (UI) element here.")]
    public TextMeshProUGUI levelText;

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