using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro; 
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public LampBlink lampBlink;
    public ArrowButtons arrowButtons;
    public SubmitButton submitButton;
    public TMP_Text levelText;
    public TMP_Text timerText;
    public TMP_Text triesText;

    private int currentLevel = 1;
    private int remainingTries;
    private float timeLeft;
    private bool isTimerActive = false;

    void Start()
    {
        // ✅ Load current level from PlayerPrefs, default to 1
        currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        StartLevel(currentLevel);
    }

    public void StartLevel(int level)
    {
        currentLevel = level;

        // ✅ Save it so next scene knows what level we’re on
        PlayerPrefs.SetInt("CurrentLevel", currentLevel);
        PlayerPrefs.Save();

        isTimerActive = false;
        timeLeft = 0;
        remainingTries = 0;

        arrowButtons.leftArrow.interactable = true;
        arrowButtons.rightArrow.interactable = true;
        submitButton.submitButton.interactable = true;

        lampBlink.StopBlinking();
        lampBlink.StartBlinkingNewWord();

        string word = lampBlink.GetRandomWord();
        if (MorseCodeData.correctAnswers.ContainsKey(word))
            Debug.Log($"[DEBUG] Correct Answer for '{word}' = {MorseCodeData.correctAnswers[word]} MHz");

        switch (level)
        {
            case 1:
                levelText.text = "Level 1: Basic Morse Challenge";
                break;

            case 2:
                levelText.text = "Level 2: Beat the 60s Timer!";
                timeLeft = 60f;
                isTimerActive = true;
                break;

            case 3:
                levelText.text = "Level 3: Only 3 Tries!";
                remainingTries = 3;
                break;

            case 4:
                levelText.text = "Level 4: Only 2 Tries!";
                remainingTries = 2;
                break;

            case 5:
                levelText.text = "Final Level: Only 1 Try!";
                remainingTries = 1;
                break;

            default:
                levelText.text = "🎉 Game Completed!";
                return;
        }

        triesText.text = remainingTries > 0 ? $"Tries: {remainingTries}" : "";
        timerText.text = isTimerActive ? $"Time: {timeLeft:F0}" : "";
    }


    void Update()
    {
        if (isTimerActive)
        {
            timeLeft -= Time.deltaTime;
            timerText.text = $"Time: {timeLeft:F0}";
            if (timeLeft <= 0)
            {
                EndLevel(false);
            }
        }
    }

    public void OnAnswer(bool correct)
    {
        if (correct)
        {
            EndLevel(true);
        }
        else
        {
            if (remainingTries > 0)
            {
                remainingTries--;
                triesText.text = $"Tries: {remainingTries}";
                if (remainingTries <= 0)
                {
                    EndLevel(false);
                }
            }
        }
    }

    private void EndLevel(bool success)
    {
        isTimerActive = false;

        if (success)
        {
            levelText.text = $"Level {currentLevel} Complete!";
            if (currentLevel < 5)
                StartCoroutine(NextLevelAfterDelay());
            else
                levelText.text = "🎉 You Finished the Game!";
        }
        else
        {
            levelText.text = $"Level {currentLevel} Failed!";
            // Restart same level after short delay
            StartCoroutine(RestartLevelAfterDelay());
        }
    }

    private IEnumerator RestartLevelAfterDelay()
    {
        yield return new WaitForSeconds(2f);
        StartLevel(currentLevel);
    }

    // ✅ Missing Coroutine Added
    // Inside LevelManager.cs, after level 1 success
    private IEnumerator NextLevelAfterDelay()
    {
        yield return new WaitForSeconds(2f);

        currentLevel++; // Go to next level

        // ✅ Save the updated level number
        PlayerPrefs.SetInt("CurrentLevel", currentLevel);
        PlayerPrefs.Save();

        string nextScene = "";

        switch (currentLevel)
        {
            case 2: nextScene = "Level2Scene"; break;
            case 3: nextScene = "Level3Scene"; break;
            case 4: nextScene = "Level4Scene"; break;
            case 5: nextScene = "Level5Scene"; break;
            default: nextScene = "HomeScene"; break;
        }

        Debug.Log($"[DEBUG] Loading Next Scene: {nextScene}");

        LevelTransition transition = FindObjectOfType<LevelTransition>();
        if (transition != null)
        {
            transition.nextSceneName = nextScene;
            transition.StartCoroutine(transition.HandleTransition());
        }
        else
        {
            SceneManager.LoadScene(nextScene);
        }
    }


}
