using UnityEngine;
using Photon.Pun; // Required for PUN
using TMPro;      // Required for TextMeshPro

public class TimerDisplay : MonoBehaviourPun
{
    [Header("UI References")]
    [Tooltip("Assign the TextMeshPro - Text (UI) element for the timer here.")]
    public TextMeshProUGUI timerText;

    [Tooltip("Assign the End Menu Panel (GameObject) when time is up.")]
    public GameObject endMenuPanel;

    [Header("Timer Settings")]
    [Tooltip("The total time allowed for assembly in seconds.")]
    public float maxTime = 240f; // 4 minutes default

    [Header("Color Thresholds (Remaining Seconds)")]
    [Tooltip("Time is start default Safety color (White).")]
    public float defaultThreshold = 30f;

    [Tooltip("Time remaining to switch to Warning color (Yellow).")]
    public float warningThreshold = 60f;

    [Tooltip("Time remaining to switch to Critical color (Red).")]
    public float criticalThreshold = 120f;

    [Tooltip("Time is up to switch to Failed color (Black).")]
    public float failedThreshold = 240f;

    [Header("Colors")]
    public Color defaultColor = Color.white;
    public Color warningColor = Color.yellow;
    public Color criticalColor = Color.red;
    public Color failedColor = Color.black;

    // Internal variables
    private float currentTime;
    private bool isTimerRunning = false;

    void Start()
    {
        // Initialize timer
        currentTime = maxTime;

        // Ensure End Menu is hidden at start
        if (endMenuPanel != null)
        {
            endMenuPanel.SetActive(false);
        }

        // Start the timer automatically (or call StartTimer() via RPC when game starts)
        if (PhotonNetwork.IsMasterClient)
        {
            photonView.RPC("StartTimer", RpcTarget.All);
        }
    }

    void Update()
    {
        if (!isTimerRunning) return;

        // Only the Master Client calculates the time to keep everyone in sync
        if (PhotonNetwork.IsMasterClient)
        {
            currentTime -= Time.deltaTime;

            // Sync time to other clients
            photonView.RPC("RpcUpdateTime", RpcTarget.Others, currentTime);

            // Check for Time Out
            if (currentTime <= 0f)
            {
                currentTime = 0f;
                photonView.RPC("RpcOnTimeRunOut", RpcTarget.All);
            }
        }

        // Update Visuals locally every frame
        UpdateVisuals(currentTime);
    }

    /// <summary>
    /// Starts the timer.
    /// </summary>
    [PunRPC]
    public void StartTimer()
    {
        currentTime = maxTime;
        isTimerRunning = true;
        UpdateVisuals(currentTime);

        // Hide End Menu if restarting
        if (endMenuPanel != null)
        {
            endMenuPanel.SetActive(false);
        }
    }

    /// <summary>
    /// RPC to update the time on all clients.
    /// </summary>
    [PunRPC]
    private void RpcUpdateTime(float time)
    {
        currentTime = time;
    }

    /// <summary>
    /// Called when time reaches 0.
    /// </summary>
    [PunRPC]
    private void RpcOnTimeRunOut()
    {
        isTimerRunning = false;
        UpdateVisuals(0f); // Ensure it shows 00:00

        // Show End Menu
        if (endMenuPanel != null)
        {
            endMenuPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Updates the text and color based on the remaining time.
    /// </summary>
    private void UpdateVisuals(float time)
    {
        if (timerText == null) return;

        // Format time as Minutes:Seconds (e.g., 04:59)
        int minutes = Mathf.FloorToInt(time / 60F);
        int seconds = Mathf.FloorToInt(time % 60F);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        // Determine Color
        if (time <= criticalThreshold)
        {
            timerText.color = criticalColor;
        }
        else if (time <= warningThreshold)
        {
            timerText.color = warningColor;
        }
        else
        {
            timerText.color = defaultColor;
        }
    }
}