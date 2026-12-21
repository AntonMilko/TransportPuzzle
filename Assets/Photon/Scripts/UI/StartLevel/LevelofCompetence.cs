using UnityEngine;
using Photon.Pun; // Required for PUN
using TMPro;
using System;      // Required for TextMeshPro

public class LevelOfCompetence : MonoBehaviourPun
{
    [Header("Stats")]
    [Tooltip("The current competence level of the player.")]
    public float currentLevel = 1f;

    [Header("UI References")]
    [Tooltip("Assign the TextMeshPro - Text (UI) element for the Level here.")]
    public TextMeshProUGUI levelText;

    [Tooltip("Assign the TextMeshPro - Text (UI) element for the Rank here.")]
    public TextMeshProUGUI rankText;

    // Internal variable to track the last known rank to avoid unnecessary UI updates
    private string currentRankTitle = "Новичок";
    internal int[] testScore;

    void Start()
    {
        // Initialize the display
        UpdateUI();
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
                Debug.Log("Excellent! Level +1");
                break;
            case 2: // 2 Correct
                changeAmount = 0.5f;
                Debug.Log("Good job! Level +0.5");
                break;
            case 1: // 1 Correct
                changeAmount = 0f;
                Debug.Log("Keep trying. Level unchanged.");
                break;
            case 0: // None Correct
                changeAmount = -1f;
                Debug.Log("Incorrect. Level -1");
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
        UpdateUI();
    }

    /// <summary>
    /// Updates the Level and Rank text elements.
    /// </summary>
    private void UpdateUI()
    {
        // 1. Update Level Text
        if (levelText != null)
        {
            levelText.text = $"{currentRankTitle}: " + currentLevel.ToString("F1");
        }

        // 2. Determine and Update Rank Title
        string newRank = DetermineRankTitle(currentLevel);

        // Only update the Rank Text if the rank has actually changed
        if (newRank != currentRankTitle)
        {
            currentRankTitle = newRank;

            if (rankText != null)
            {
                rankText.text = $"{newRank}: " + currentRankTitle.AsMemory();
            }
        }
    }

    /// <summary>
    /// Determines the rank title based on the provided level.
    /// </summary>
    private string DetermineRankTitle(float level)
    {
        // --- POSITIVE PROGRESSION ---
        if (level >= 25)
        {
            return "Мастер";
        }
        else if (level >= 19)
        {
            return "Профессор";
        }
        else if (level >= 13)
        {
            return "Учёный";
        }
        else if (level >= 7)
        {
            return "Профессионал";
        }
        // --- NEGATIVE REGRESSION ---
        else if (level <= -23)
        {
            return "Падаван";
        }
        else if (level <= -17)
        {
            return "Студент";
        }
        else if (level <= -11)
        {
            return "Ученик";
        }
        else if (level <= -5)
        {
            return "Юнлинг";
        }
        else
        {
            // Levels between -5 and 7 (exclusive) remain "Новичок"
            return "Новичок";
        }
    }

    internal void CompareCurrentPoint()
    {
        throw new NotImplementedException();
    }
}