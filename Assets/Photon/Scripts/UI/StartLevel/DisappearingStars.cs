using UnityEngine;
using Photon.Pun; // Required for PUN
using UnityEngine.UI;
using System; // Required for UI Images

public class DisappearingStars : MonoBehaviourPunCallbacks
{
    [Header("UI References")]
    [SerializeField]
    private Image[] starImages;

    [SerializeField]
    private GameObject endMenuPanel; // Assign the End Menu Panel GameObject here, when time is up

    [SerializeField]
    private GameObject endMenuPanel2; // Assign the End Menu Panel GameObject here, when stage is already completed

    [Header("Time Settings (in seconds)")]
    [SerializeField]
    private readonly float timeToKeep3StarsStar_Disappearing = 30f;

    [SerializeField]
    private readonly float timeToKeep2StarsStar_Disappearing = 60f;

    [SerializeField]
    private readonly float timeToKeep1StarStar_Disappearing = 120f;

    [SerializeField]
    private readonly float timeToKeep0StarsStar_Disappearing = 240f;

    [Header("Visuals")]
    [SerializeField]
    private Color activeColor = Color.yellow;

    [SerializeField]
    private Color inactiveColor = Color.black;

    // Internal variables
    private float assemblyTime = 0f;
    private readonly bool isTimerRunning = false;
    private readonly bool isStageCompleted = false;
    private readonly bool isStageFailed = false;

    public float TimeToKeep3StarsStar_Disappearing => timeToKeep3StarsStar_Disappearing;
    public float TimeToKeep2StarsStar_Disappearing => timeToKeep2StarsStar_Disappearing;
    public float TimeToKeep1StarsStar_Disappearing => timeToKeep1StarsStar_Disappearing;
    public float TimeToKeep0StarsStar_Disappearing => timeToKeep0StarsStar_Disappearing;

    public float timeToKeep1StarsStar_Disappearing { get; private set; }

    public bool IsTimerRunning => isTimerRunning;
    public bool IsStageCompleted => isStageCompleted;
    public bool IsStageFailed => isStageFailed;

    void Start()
    {
        // Initialize stars to active state (assuming we start with them)
        ResetStarVisuals(true);
    }

    void Update()
    {
        // Only the Master Client calculates the time to keep everyone in sync
        if (PhotonNetwork.IsMasterClient && isTimerRunning)
        {
            assemblyTime += Time.deltaTime;
        }
    }

    public void StartTimer()
    {
        StartTimer(isTimerRunning);
    }

    /// <summary>
    /// Starts the assembly timer.
    /// </summary>
    public void StartTimer(bool isTimerRunning)
    {
        assemblyTime = 0f;
        isTimerRunning = true;
        ResetStarVisuals(true); // Ensure stars are visible at start
    }

    public bool GetIsTimerRunning()
    {
        return isTimerRunning;
    }

    /// <summary>
    /// Stops the timer, calculates lost stars, and syncs the result.
    /// Call this when the 6x6 vehicle is complete.
    /// </summary>
    public void OnAssemblyComplete(bool isTimerRunning)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            isTimerRunning = false;

            // Calculate Stars based purely on time
            int stars = CalculateStarsStar_Disappearing(assemblyTime);

            // Sync the result to all clients
            photonView.RPC("RpcUpdateStars", RpcTarget.All, stars, assemblyTime);
        }
    }

    private int CalculateStarsStar_Disappearing(float assemblyTime)
    {
        throw new NotImplementedException();
    }

    private float GetTimeToKeep1StarStar_Disappearing()
    {
        return timeToKeep1StarStar_Disappearing;
    }

    private float GetTimeToKeep2StarsStar_Disappearing()
    {
        return timeToKeep2StarsStar_Disappearing;
    }

    private float GetTimeToKeep3StarsStar_Disappearing()
    {
        return timeToKeep3StarsStar_Disappearing;
    }

    /// <summary>
    /// Determines the star rating based on time.
    /// </summary>
    private int CalculateStars(float time, float timeToKeepCalculateStarsStar_Disappearing, float timeToKeep1StarStar_Disappearing, float timeToKeep2StarsStar_Disappearing, float timeToKeep3StarsStar_Disappearing)
    {
        if (time <= timeToKeep3StarsStar_Disappearing)
        {
            return 3;
        }
        else if (time <= timeToKeep2StarsStar_Disappearing)
        {
            return 2;
        }
        else if (time <= timeToKeep1StarStar_Disappearing)
        {
            return 1;
        }
        else
        {
            return 0;
        }
    }

    /// <summary>
    /// RPC to update the star display and show End Menu on all clients.
    /// </summary>
    [PunRPC]
    private void RpcUpdateStars(int starCount, float finalTime)
    {
        // Loop through the star images
        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] != null)
            {
                // If the index is less than the count, the star is kept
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

        // Check if stars went to 0 (Logic: if you drop to 1 star, it counts as "Time Ran Out" for this requirement)
        // Or simply if finalTime exceeds the 2-star threshold
        if (finalTime > timeToKeep2StarsStar_Disappearing || starCount == 0)
        {
            if (endMenuPanel != null)
            {
                endMenuPanel.SetActive(true);
            }
        }

        Debug.Log("Stars Remaining: " + starCount);
    }

    /// <summary>
    /// Resets all stars to the active color.
    /// </summary>
    private void ResetStarVisuals(bool active)
    {
        foreach (Image img in starImages)
        {
            if (img != null)
            {
                img.color = active ? activeColor : inactiveColor;
            }
        }
    }

    public override bool Equals(object obj)
    {
        return obj is DisappearingStars stars &&
               base.Equals(obj) &&
               timeToKeep1StarStar_Disappearing == stars.timeToKeep1StarStar_Disappearing;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), timeToKeep1StarStar_Disappearing);
    }
}