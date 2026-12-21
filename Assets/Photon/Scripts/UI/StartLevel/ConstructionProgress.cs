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
    private bool isTimeRanOut = false;

    /// <summary>
    /// Call this method whenever a player places a correct part.
    /// This method is an RPC, so it can be called by any client.
    /// </summary>  
    public void AddPart()
    {
        currentPartsPlaced++;

        // Check if construction is finished
        if (currentPartsPlaced >= totalPartsRequired)
        {
            RpcShowQuiz();
        }
    }

    /// <summary>
    /// RPC to show the quiz panel on all clients.
    /// </summary>
    [PunRPC]
    private void RpcShowQuiz()
    {
        currentPartsPlaced = totalPartsRequired;
        isConstructionComplete = true;
        quizPanel.SetActive(true);
    }

    /// <summary>
    /// Call this when the time runs out.
    /// This forces the End Menu to appear, overriding the assembly status.
    /// </summary>
    public void OnTimeRanOut()
    {
        if (!isConstructionComplete)
        {
            RpcShowResults();
        }
    }

    /// <summary>
    /// RPC to show the end menu panel on all clients.
    /// </summary>
    [PunRPC]
    private void RpcShowResults()
    {
        isTimeRanOut = true;
        endMenuPanel.SetActive(true);
    }
}