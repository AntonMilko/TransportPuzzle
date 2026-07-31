using UnityEngine;
using Photon.Pun; // Required for PUN
using UnityEngine.UI; // Required for UI Images

public class AppearingStars : MonoBehaviourPun
{
    [Header("UI References")]
    [Tooltip("Assign the Image GameObjects for the stars here (Star 1, Star 2, Star 3).")]
    public Image[] starImages;

    [Header("Time Settings (in seconds)")]
    [Tooltip("Time required to get 3 Stars.")]
    public float timeFor3Stars = 30f;

    [Tooltip("Time required to get 2 Stars.")]
    public float timeFor2Stars = 60f;

    [Tooltip("Time required to get 1 Star.")]
    public float timeFor1Star = 120f;

    [Tooltip("Time required to get 0 Star.")]
    public float timeFor0Star = 240f;

    [Header("Visuals")]
    [Tooltip("The color for earned stars.")]
    public Color activeColor = Color.yellow;

    [Tooltip("The color for unearned stars (transparent or black).")]
    public Color inactiveColor = Color.black;

    // Internal variables
    private float assemblyTime = 0f;
    private bool isTimerRunning = false;

    void Start()
    {
        // Initialize stars to inactive state
        ResetStarVisuals();
    }

    void Update()
    {
        // Only the Master Client calculates the time to keep everyone in sync
        if (PhotonNetwork.IsMasterClient && isTimerRunning)
        {
            assemblyTime += Time.deltaTime;
        }
    }

    /// <summary>
    /// Starts the assembly timer.
    /// </summary>
    public void StartTimer()
    {
        assemblyTime = 0f;
        isTimerRunning = true;

        // Reset UI
        ResetStarVisuals();
    }

    /// <summary>
    /// Stops the timer, calculates stars, and syncs the result.
    /// Call this when the 6x6 vehicle is complete.
    /// </summary>
    public void OnAssemblyComplete()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            isTimerRunning = false;

            // Calculate Stars based purely on time
            int stars = CalculateStars(assemblyTime);

            // Sync the result to all clients
            photonView.RPC("RpcShowStars", RpcTarget.All, stars);
        }
    }

    /// <summary>
    /// Determines the star rating based on time.
    /// Note: This does NOT check the player's competence level.
    /// </summary>
    private int CalculateStars(float time)
    {
        if (time <= timeFor3Stars)
        {
            return 3;
        }
        else if (time <= timeFor2Stars)
        {
            return 2;
        }
        else if (time > timeFor1Star)
        {
            return 1;
        }
        else
        {
            return 0;
        }
    }

    /// <summary>
    /// RPC to update the star display on all clients.
    /// </summary>
    [PunRPC]
    private void RpcShowStars(int starCount)
    {
        // Loop through the star images
        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] != null)
            {
                // If the index is less than the count, the star is earned
                if (i < starCount)
                {
                    starImages[i].color = activeColor;
                }
                else
                {
                    starImages[i].color = inactiveColor;
                }
            }
        }

        Debug.Log("Stars Awarded: " + starCount);
    }

    /// <summary>
    /// Resets all stars to the inactive color.
    /// </summary>
    private void ResetStarVisuals()
    {
        foreach (Image img in starImages)
        {
            if (img != null)
            {
                img.color = inactiveColor;
            }
        }
    }
}