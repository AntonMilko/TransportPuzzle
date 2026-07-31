using UnityEngine;
using Photon.Pun; // Required for PUN
using UnityEngine.UI; // Required for UI Images

public class IndicatorSuccessForEndMenu : MonoBehaviourPun
{
    [Header("UI References")]
    [Tooltip("The Image (Indicator) that will move to the right.")]
    public RectTransform indicatorImage;

    [Tooltip("The parent RectTransform that defines the movement area.")]
    public RectTransform movementArea;

    [Header("Settings")]
    [Tooltip("The maximum time allowed (in seconds).")]
    public float successTime = 30f;
    public float acceptableTime = 60f;
    public float normalTime = 120f;
    public float failTime = 240f;

    [Tooltip("The target X position (anchored position) for a perfect time.")]
    public float targetSuccessX = 300f;

    [Tooltip("Speed of the animation.")]
    public float moveSpeed = 5f;

    [Header("Colors")]
    [Tooltip("Color for a fast assembly (Success).")]
    public Color successColor = Color.green;

    [Tooltip("Color for an acceptable assembly.")]
    public Color acceptableColor = Color.blue;

    [Tooltip("Color for a slow assembly (Normal).")]
    public Color normalColor = Color.yellow;

    [Tooltip("Color for a failed assembly.")]
    public Color failColor = Color.black;

    // Internal variables
    private Vector2 targetPosition;
    private Color targetColor;
    private bool isMoving = false;
    private bool maxTime;

    void Start()
    {
        // Initialize indicator at the start position (Left)
        if (indicatorImage != null)
        {
            indicatorImage.anchoredPosition = new Vector2(0, indicatorImage.anchoredPosition.y);

            // Initialize color to default (White or Gray)
            Image imgComponent = indicatorImage.GetComponent<Image>();
            if (imgComponent != null) imgComponent.color = Color.gray;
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
                imgComponent.color = targetColor;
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
            targetPosition = new Vector2(0, indicatorImage.anchoredPosition.y);
            Debug.Log("Time ran out. Indicator stays black/Left.");
        }
        else
        {
            // Calculate percentage (0.0 to 1.0)
            // Lower time = Higher percentage = Further to the right
            float percentage = 1f - (assemblyTime);

            // Calculate new X position
            float newX = percentage * targetSuccessX;
            targetPosition = new Vector2(newX, indicatorImage.anchoredPosition.y);

            // Determine Color based on percentage
            if (percentage > 0.66f)
            {
                targetColor = successColor; // Fast (Green)
            }
            else
            {
                targetColor = acceptableColor; // Acceptable (Yellow)
            }

            Debug.Log("Assembly Complete. Moving indicator to: " + targetPosition);
        }

        isMoving = true;
    }

    /// <summary>
    /// Resets the indicator to the start (Left).
    /// Call this when restarting the stage.
    /// </summary>
    [PunRPC]
    public void ResetIndicator()
    {
        if (indicatorImage != null)
        {
            indicatorImage.anchoredPosition = new Vector2(0, indicatorImage.anchoredPosition.y);
            Image imgComponent = indicatorImage.GetComponent<Image>();
            if (imgComponent != null) imgComponent.color = Color.gray;
        }
        targetPosition = indicatorImage.anchoredPosition;
        targetColor = Color.gray;
        isMoving = false;
    }
}