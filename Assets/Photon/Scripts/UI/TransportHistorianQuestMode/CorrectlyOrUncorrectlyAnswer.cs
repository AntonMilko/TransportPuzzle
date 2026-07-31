using UnityEngine;
using Photon.Pun; // Required for PUN
using UnityEngine.UI; // Required for Buttons and Colors
using TMPro;
using System.Collections.Generic; // Required for TextMeshPro

public class PuzzleAnswerManager : MonoBehaviourPun
{
    [Header("UI References")]
    [Tooltip("The panel containing the current question and answers.")]
    public GameObject quizPanel;

    [Tooltip("The panel displayed after the last question.")]
    public GameObject resultPanel;

    [Tooltip("Text element to display the question.")]
    public TextMeshProUGUI questionText;

    [Header("Settings")]
    [Tooltip("Answer button that you click it.")]
    public Button answerButton;

    [Tooltip("The answer is correct or not.")]
    public bool isCorrect = true;

    [Header("Colors")]
    public Color correctColor = Color.green;
    public Color incorrectColor = Color.red;
    public Color defaultColor = Color.white;

    // Internal variables
    private int currentQuestionIndex = 0;
    private int totalQuestions = 0;
    private bool isWaiting = false; // Prevents clicking while feedback is showing
    private IEnumerable<Button> answerButtons;

    void Start()
    {
        // Ensure Result Panel is hidden at start
        if (resultPanel != null)
        {
            resultPanel.SetActive(false);
        }
    }

    /// <summary>
    /// Call this to start the quiz (e.g., when construction finishes).
    /// </summary>
    [PunRPC]
    public void StartQuiz()
    {
        currentQuestionIndex = 0;
        isWaiting = false;

        // Show Quiz Panel
        if (quizPanel != null) quizPanel.SetActive(true);
        if (resultPanel != null) resultPanel.SetActive(false);

        ShowQuestion();
    }

    /// <summary>
    /// Displays the current question.
    /// </summary>
    private void ShowQuestion()
    {
        // Safety check
        if (currentQuestionIndex >= totalQuestions)
        {
            ShowResults();
            return;
        }

        // Reset button colors to default
        ResetButtonColors();

        // Note: Ensure your Button Texts are updated here if they are dynamic
    }

    /// <summary>
    /// Called when a player clicks an answer button.
    /// </summary>
    /// <param name="selectedAnswer">The answer string (e.g., "A", "B", "C").</param>
    public void OnAnswerSelected(string selectedAnswer)
    {
        // Prevent double clicking or clicking during feedback delay
        if (isWaiting) return;

        // Only the Master Client processes the logic to ensure sync
        if (PhotonNetwork.IsMasterClient)
        {
            // Sync the result to all clients (Color change + Next Step)
            photonView.RPC("RpcProcessAnswerResult", RpcTarget.All, selectedAnswer, isCorrect);
        }
    }

    /// <summary>
    /// RPC to handle the visual feedback (Color change) and progression.
    /// </summary>
    [PunRPC]
    private void RpcProcessAnswerResult(string selectedAnswer, bool isCorrect)
    {
        isWaiting = true;

        // 1. Change Button Colors
        HighlightAnswer(selectedAnswer, isCorrect);
    }

    /// <summary>
    /// Highlights the selected button Green (Correct) or Red (Incorrect).
    /// </summary>
    private void HighlightAnswer(string selectedAnswer, bool isCorrect)
    {
        // Find the button that corresponds to the selected answer
        // This assumes the buttons are ordered or you have a way to map them.
        // For this example, we iterate through the array. 
        // Ideally, pass the Button Index instead of the string.

        Button selectedButton = null;

        if (selectedButton != null)
        {
            ColorBlock colors = selectedButton.colors;

            if (isCorrect)
            {
                colors.normalColor = correctColor;
                colors.highlightedColor = correctColor;
                colors.pressedColor = correctColor;
            }
            else
            {
                colors.normalColor = incorrectColor;
                colors.highlightedColor = incorrectColor;
                colors.pressedColor = incorrectColor;
            }

            selectedButton.colors = colors;
        }
    }

    /// <summary>
    /// Resets buttons to their default color.
    /// </summary>
    private void ResetButtonColors()
    {
        foreach (Button btn in answerButtons)
        {
            if (btn != null)
            {
                ColorBlock colors = btn.colors;
                colors.normalColor = defaultColor;
                colors.highlightedColor = defaultColor;
                colors.pressedColor = defaultColor;
                btn.colors = colors;
            }
        }
    }

    /// <summary>
    /// Called after the feedback delay to move forward.
    /// </summary>
    private void ProceedToNextStep()
    {
        isWaiting = false;

        // Check if we have more questions
        if (currentQuestionIndex + 1 < totalQuestions)
        {
            currentQuestionIndex++;
            ShowQuestion();
        }
        else
        {
            ShowResults();
        }
    }

    /// <summary>
    /// Hides the quiz and shows the result panel.
    /// </summary>
    private void ShowResults()
    {
        if (quizPanel != null) quizPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(true);

        Debug.Log("Quiz Finished. Showing Results.");
    }

    // Optional: Reset for replay
    [PunRPC]
    public void ResetQuiz()
    {
        currentQuestionIndex = 0;
        isWaiting = false;
        if (quizPanel != null) quizPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);
        ResetButtonColors();
    }
}