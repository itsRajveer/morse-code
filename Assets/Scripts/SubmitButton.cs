using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SubmitButton : MonoBehaviour
{
    public LampBlink lampBlink;
    public ArrowButtons arrowButtons;
    public Button submitButton;
    public LevelManager levelManager;  // ✅ Add this line

    private Dictionary<string, float> correctAnswers = MorseCodeData.correctAnswers;

    private void Start()
    {
        submitButton.interactable = true;
    }

    public void SubmitButtonClick()
    {
        string currentWord = lampBlink.GetRandomWord();
        float currentFrequency = arrowButtons.GetCurrentFrequency();

        bool isCorrect = false;

        if (correctAnswers.ContainsKey(currentWord))
        {
            float correctFrequency = correctAnswers[currentWord];
            if (Mathf.Approximately(currentFrequency, correctFrequency))
            {
                Debug.Log("Correct!");
                lampBlink.StopBlinking();
                arrowButtons.DisableButtons();
                submitButton.interactable = false;
                isCorrect = true;
            }
            else
            {
                Debug.Log("Wrong Answer!");
            }
        }

        // ✅ Notify LevelManager of the result
        if (levelManager != null)
            levelManager.OnAnswer(isCorrect);
    }
}
