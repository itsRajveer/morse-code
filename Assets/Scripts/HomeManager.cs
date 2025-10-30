using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomeManager : MonoBehaviour
{
    public Button startButton;

    public void Start()
    {
        Debug.Log("before on click");
        startButton.onClick.AddListener(StartGame);
        Debug.Log("after on click");
    }

    public void StartGame()
    {
        PlayerPrefs.DeleteKey("CurrentLevel"); // ✅ reset progress
        Debug.Log("in start game");
        SceneManager.LoadScene("Level1Scene");
    }

}
