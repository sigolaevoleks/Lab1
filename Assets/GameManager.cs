using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI questionText;

    [Header("Game Settings")]
    public string correctAnswer = "Kyiv";

    // This function will be triggered by your buttons
    public void CheckAnswer(string playerChoice)
    {
        if (playerChoice == correctAnswer)
        {
            // Logic for a correct answer
            Debug.Log("Result: Correct!");
            questionText.text = "Correct! You move to the next level.";
        }
        else
        {
            // Logic for an incorrect answer
            Debug.Log("Result: Incorrect.");
            questionText.text = "Game Over! Better luck next time.";
        }
    }
}