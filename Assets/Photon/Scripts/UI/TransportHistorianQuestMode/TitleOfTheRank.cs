using UnityEngine;
using Photon.Pun; // Required for PUN
using TMPro;      // Required for TextMeshPro

public class TitleOfTheRank : MonoBehaviourPunCallbacks
{
    [Header("Stats")]
    [SerializeField]
    private float currentLevel = 1f;

    [Header("UI References")]
    [SerializeField]
    private TextMeshProUGUI rankText;

    // Private variable to store the current rank string
    private string currentRankTitle = "Новичок";

    public static float _resultRankTitle;

    public static string resultRank;

    void Start()
    {
        // Initialize the rank based on the starting level
        UpdateRankTitle();
    }

    void Update()
    {
        // Constantly check if the level has changed (in case it's updated by another script)
        // Note: For better performance, you could call UpdateRankTitle() explicitly from the LevelNumber script.
        UpdateRankTitle();
    }

    /// <summary>
    /// Determines the rank title based on the currentLevel.
    /// </summary>
    private void UpdateRankTitle()
    {
        string newRank = "Новичок"; // Default

        // --- POSITIVE PROGRESSION ---
        if (currentLevel >= 25)
        {
            newRank = "Мастер";
        }
        else if (currentLevel >= 19)
        {
            newRank = "Профессор";
        }
        else if (currentLevel >= 13)
        {
            newRank = "Учёный";
        }
        else if (currentLevel >= 7)
        {
            newRank = "Профессионал";
        }
        // --- NEGATIVE REGRESSION ---
        else if (currentLevel <= -23)
        {
            newRank = "Юнлинг";
        }
        else if (currentLevel <= -17)
        {
            newRank = "Ученик";
        }
        else if (currentLevel <= -11)
        {
            newRank = "Студент";
        }
        else if (currentLevel <= -5)
        {
            newRank = "Падаван";
        }
        else
        {
            // Levels between -5 and 7 (exclusive) remain "Новичок"
            newRank = "Новичок";
        }

        // Only update the UI if the rank has actually changed
        if (newRank != currentRankTitle)
        {
            currentRankTitle = newRank;

            // Update the UI locally
            if (rankText != null)
            {
                rankText.text = "Rank: " + currentRankTitle;
            }

            // Optional: Log the change
            Debug.Log("Rank Updated to: " + currentRankTitle);
        }
    }

    public static void UpdateTotalRankTitle()
    {
        // Update the rank based on the resultLevel
        if (_resultRankTitle >= 25)
        {
            resultRank = "Мастер";
        }
        else if (_resultRankTitle >= 19)
        {
            resultRank = "Профессор";
        }
        else if (_resultRankTitle >= 13)
        {
            resultRank = "Учёный";
        }
        else if (_resultRankTitle >= 7)
        {
            resultRank = "Профессионал";
        }
        else if (_resultRankTitle <= -23)
        {
            resultRank = "Юнлинг";
        }
        else if (_resultRankTitle <= -17)
        {
            resultRank = "Ученик";
        }
        else if (_resultRankTitle <= -11)
        {
            resultRank = "Студент";
        }
        else if (_resultRankTitle <= -5)
        {
            resultRank = "Падаван";
        }
        else
        {
            resultRank = "Новичок";
        }
    }

    /// <summary>
    /// Call this method to update the level from another script.
    /// </summary>
    public void SetLevel(float newLevel)
    {
        currentLevel = newLevel;
        // UpdateRankTitle() will be called automatically in the next Update frame,
        // or you can call it here immediately if needed.
    }

    public static void SetResultLevel(float resultRank)
    {
        _resultRankTitle = resultRank;
    }
}