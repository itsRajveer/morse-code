using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class LevelTransition : MonoBehaviour
{
    public TMP_Text levelTitle;
    public string nextSceneName = "";

    void Start()
    {
        StartCoroutine(HandleTransition());
    }

    public IEnumerator HandleTransition()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        int currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);

        if (levelTitle != null)
            levelTitle.text = $"Loading Level {currentLevel}...";

        yield return new WaitForSeconds(3f);

        if (currentScene.StartsWith("Level") && !currentScene.Contains("Morse"))
        {
            SceneManager.LoadScene("MorseCodeScene");
        }
        else if (currentScene.Contains("Morse"))
        {
            int nextLevel = currentLevel + 1;
            PlayerPrefs.SetInt("CurrentLevel", nextLevel);
            PlayerPrefs.Save();

            string nextScene = $"Level{nextLevel}Scene";
            if (nextLevel > 5)
                nextScene = "HomeScene";

            Debug.Log($"[DEBUG] From MorseCode → loading {nextScene}");
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
