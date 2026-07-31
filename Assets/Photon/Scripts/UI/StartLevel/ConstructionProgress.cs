using UnityEngine;
using Photon.Pun; // Required for PUN
using UnityEngine.UI; // Required for UI Images
using UnityEngine.SceneManagement; // Required for Scene Management
using System; // Required for DateTime

public class ConstructionProgress : MonoBehaviourPunCallbacks
{
    [Header("UI Panels")]
    [Tooltip("The panel containing the Quiz Quest UI.")]
    public GameObject quizPanel;

    [Tooltip("The panel displayed if you already passed quiz or time ran out.")]
    public GameObject endMenuPanel; // This acts as the End Menu

    [Header("Settings")]
    [Tooltip("Total number of parts required to complete the 6x6 transport.")]
    public int totalPartsRequired = 36; // 6x6 grid = 36 parts

    // Internal variables
    private int currentPartsPlaced = 0;
    private bool isConstructionComplete = false;
    private bool isVehicleAssembledOnTheTime = false;
    private bool quizPassed = false;
    private readonly bool isTimeRanOut = false;

    void Start()
    {
        // Ensure the Quiz Panel is hidden at start
        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }

        // Ensure Result Panel is hidden
        if (endMenuPanel != null)
        {
            endMenuPanel.SetActive(false);
        }
    }

    /// <summary>
    /// Call this method whenever a player places a correct part.
    /// This method is an RPC, so it can be called by any client.
    /// </summary>
    [PunRPC]
    public void AddPart()
    {
        if (isConstructionComplete) return;

        currentPartsPlaced++;

        // Check if construction is finished
        if (currentPartsPlaced >= totalPartsRequired)
        {
            CompleteConstruction();
        }
    }

    /// <summary>
    /// Handles the logic when construction is finished.
    /// </summary>
    private void CompleteConstruction()
    {
        isConstructionComplete = true;
        Debug.Log("Construction Complete!");

        // Scenario A: Time has NOT run out -> Show Quiz
        if (!isVehicleAssembledOnTheTime)
        {
            ShowQuiz();
        }
        // Scenario B: Time ran out earlier -> Show End Menu
        else if (isTimeRanOut)
        {
            ShowResults();
        }
        // Scenario C: Time has NOT run out after Quiz -> Show End Menu
        else if (quizPassed)
        {
            ShowResults();
        }
    }

    /// <summary>
    /// Shows the Quiz Panel for everyone.
    /// </summary>
    private void ShowQuiz()
    {
        if (quizPanel != null)
        {
            photonView.RPC("RpcShowQuiz", RpcTarget.All);
        }
    }

    /// <summary>
    /// RPC to show the quiz panel on all clients.
    /// </summary>
    [PunRPC]
    private void RpcShowQuiz()
    {
        if (quizPanel != null)
        {
            quizPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Call this when the time runs out.
    /// This forces the End Menu to appear, overriding the assembly status.
    /// </summary>
    public void OnTimeRanOut()
    {
        if (!isVehicleAssembledOnTheTime)
        {
            isVehicleAssembledOnTheTime = true;
            Debug.Log("Time Ran Out!");

            // Immediately show the End Menu (end Menu Panel)
            ShowResults();
        }
    }

    /// <summary>
    /// Hides the quiz and shows the End Menu (end Menu Panel).
    /// </summary>
    private void ShowResults()
    {
        // Hide Quiz if it's open
        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }

        // Show End Menu
        if (endMenuPanel != null)
        {
            photonView.RPC("RpcShowResults", RpcTarget.All);
        }
    }

    /// <summary>
    /// RPC to show the end menu panel on all clients.
    /// </summary>
    [PunRPC]
    private void RpcShowResults()
    {
        if (endMenuPanel != null)
        {
            endMenuPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Call this when the Quiz is finished successfully.
    /// </summary>
    public void OnQuizPassed()
    {
        quizPassed = true;
        Debug.Log("Quiz Passed.");

        // Requirement: Even if assembled on time, passing quiz leads to End Menu
        ShowResults();
    }

    // Optional: Reset for a new round
    [PunRPC]
    public void ResetProgress()
    {
        currentPartsPlaced = 0;
        isConstructionComplete = false;
        isVehicleAssembledOnTheTime = false;
        quizPassed = false;
        if (quizPanel != null) quizPanel.SetActive(false);
        if (endMenuPanel != null) endMenuPanel.SetActive(false);
    }

    internal static void Instance(string v, RpcTarget allBuffered)
    {
        throw new NotImplementedException();
    }
}