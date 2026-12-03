using UnityEngine;
using Photon.Pun; // Required for PUN

public class ToolsManager : MonoBehaviourPunCallbacks
{
    [Header("UI References")]
    [Tooltip("The array of Tool GameObjects (e.g., Wrench, Hammer).")]
    public GameObject[] tools;

    [Header("Scene References")]
    [Tooltip("The Quiz Panel.")]
    public GameObject quizPanel;

    [Tooltip("The panel appeared if time ran out or after you passed the Quiz.")]
    public GameObject endMenuPanel;

    // Internal state
    private bool toolsVisible = true;

    void Start()
    {
        // Ensure tools are visible when the stage starts
        SetToolsActive(true);
    }

    // --- PUBLIC EVENTS ---

    /// <summary>
    /// Call this when the 6x6 vehicle assembly is complete.
    /// Hides the tools.
    /// </summary>
    public void OnAssemblyComplete()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            SetToolsActive(false);

            // Trigger the Quiz Panel visibility
            photonView.RPC("RpcShowQuiz", RpcTarget.All, true);
        }
    }

    /// <summary>
    /// Call this when the time runs out.
    /// Hides the tools and shows the End Menu.
    /// </summary>
    public void OnTimeRanOut()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            SetToolsActive(false);

            // Trigger the End Menu visibility
            photonView.RPC("RpcShowEndMenu", RpcTarget.All, true);
        }
    }

    // --- UI LOGIC ---

    /// <summary>
    /// Helper function to enable/disable all tool objects.
    /// </summary>
    private void SetToolsActive(bool isActive)
    {
        toolsVisible = isActive;

        if (tools != null)
        {
            foreach (GameObject tool in tools)
            {
                if (tool != null)
                {
                    tool.SetActive(isActive);
                }
            }
        }
    }

    // --- PUN RPCs ---

    /// <summary>
    /// RPC to show/hide the Quiz Panel on all clients.
    /// </summary>
    [PunRPC]
    private void RpcShowQuiz(bool show)
    {
        if (quizPanel != null)
        {
            quizPanel.SetActive(show);
        }
    }

    /// <summary>
    /// RPC to show/hide the End Menu on all clients.
    /// </summary>
    [PunRPC]
    private void RpcShowEndMenu(bool show)
    {
        if (endMenuPanel != null)
        {
            endMenuPanel.SetActive(show);
        }
    }
}