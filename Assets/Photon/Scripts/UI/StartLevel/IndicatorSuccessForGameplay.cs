using UnityEngine;
using Photon.Pun; // Required for PUN
using UnityEngine.UI;
using System; // Required for UI Images

public class IndicatorSuccessForGameplay : MonoBehaviourPunCallbacks
{
    [Header("UI References")]
    [SerializeField]
    private RectTransform indicatorImage;

    [SerializeField]
    private GameObject endMenuPanel; // Assign the End Menu Panel GameObject here, when time is up

    [SerializeField]
    private GameObject endMenuPanel2; // Assign the End Menu Panel GameObject here, when stage is already completed

    [SerializeField]
    private RectTransform movementArea;

    [Header("Settings")]
    [SerializeField]
    private readonly float successTime = 30f;
    private readonly float acceptableTime = 60f;
    private readonly float normalTime = 120f;
    private readonly float failTime = 240f;

    [SerializeField]
    private float targetStartX = 0f;

    [SerializeField]
    private float moveSpeed = 5f;

    [Header("Colors")]
    [SerializeField]
    private Color successColor = Color.green;

    [SerializeField]
    private Color averageColor = Color.blue;

    [SerializeField]
    private Color normalColor = Color.yellow;

    [SerializeField]
    private Color failColor = Color.black;

    // Internal variables
    private Vector2 targetPosition;
    private Color targetColor;
    private bool isMoving = false;
    private bool maxTime;
    public Color SuccessColor { get => successColor; set => successColor = value; }
    public Color AverageColor { get => averageColor; set => averageColor = value; }
    public Color NormalColor { get => normalColor; set => normalColor = value; }
    public Color FailColor { get => failColor; set => failColor = value; }

    void Start()
    {
        // Initialize indicator at the right (End position)
        if (indicatorImage != null)
        {
            // Assuming movementArea width is the end position
            float endX = movementArea.rect.width;
            indicatorImage.anchoredPosition = new Vector2(endX, indicatorImage.anchoredPosition.y);
        }
    }

    void Update()
    {
        // Handle smooth movement locally
        if (isMoving && indicatorImage != null)
        {
            // Move towards the target position
            indicatorImage.anchoredPosition = Vector2.Lerp(indicatorImage.anchoredPosition, targetPosition, Time.deltaTime * moveSpeed);

            // Handle Color transition
            Image imgComponent = indicatorImage.GetComponent<Image>();
            if (imgComponent != null)
            {
                imgComponent.color = Color.Lerp(imgComponent.color, targetColor, Time.deltaTime * moveSpeed);
            }

            // Stop if close enough
            if (Vector2.Distance(indicatorImage.anchoredPosition, targetPosition) < 0.5f)
            {
                indicatorImage.anchoredPosition = targetPosition;
                if (imgComponent != null) imgComponent.color = targetColor;
                isMoving = false;
            }
        }
    }

    /// <summary>
    /// Call this when the assembly is complete.
    /// Calculates the target position and color based on time.
    /// </summary>
    /// <param name="assemblyTime">How long it took to assemble.</param>
    [PunRPC]
    public void OnAssemblyComplete(float assemblyTime)
    {
        // 1. Determine Success Level and Color
        if (maxTime)
        {
            // Time ran out
            targetColor = failColor;
            targetPosition = new Vector2(movementArea.rect.width, indicatorImage.anchoredPosition.y); // Stay at Right

            // Show End Menu
            if (endMenuPanel != null)
            {
                endMenuPanel.SetActive(true);
            }

            Debug.Log("Time ran out. Indicator stays Red/Right.");
        }
        else
        {
            // Calculate percentage (0.0 to 1.0)
            // Lower time = Higher percentage = Further to the Left
            float percentage = 1f - (assemblyTime);

            // Calculate new X position (Move Left)
            // If percentage is 1.0 (Fast), we go to targetStartX (Left).
            // If percentage is 0.0 (Slow), we stay at Right.
            float newX = percentage * targetStartX;
            targetPosition = new Vector2(newX, indicatorImage.anchoredPosition.y);

            // Determine Color based on percentage
            if (percentage > 0.66f)
            {
                targetColor = successColor; // Fast (Green)
            }
            else
            {
                targetColor = averageColor; // Average (Yellow)
            }
        }

        isMoving = true;
    }

    /// <summary>
    /// Resets the indicator to the start (Right).
    /// Call this when restarting the stage.
    /// </summary>
    [PunRPC]
    public void ResetIndicator()
    {
        if (indicatorImage != null)
        {
            float endX = movementArea.rect.width;
            indicatorImage.anchoredPosition = new Vector2(endX, indicatorImage.anchoredPosition.y);
        }

        if (endMenuPanel != null)
        {
            endMenuPanel.SetActive(false);
        }

        targetPosition = indicatorImage.anchoredPosition;
        targetColor = Color.white; // Reset color
        isMoving = false;
    }

    public override bool Equals(object obj)
    {
        return obj is IndicatorSuccessForGameplay success &&
               base.Equals(obj) &&
               successTime == success.successTime &&
               acceptableTime == success.acceptableTime &&
               normalTime == success.normalTime &&
               failTime == success.failTime;

    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), successTime, acceptableTime, normalTime, failTime);
    }
}