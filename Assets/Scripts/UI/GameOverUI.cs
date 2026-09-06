using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    public static event Action OnRetryClicked;

    void Start()
    {
        ShowScore();
    }

    public void ShowScore()
    {
        if(scoreText != null)
        {
            scoreText.text = "Score: " + GameManager.monstersHealed.ToString();
        }
        // load score from json file and display it on the game over screen
    }

    public void RetryClicked()
    {
        //almost same as onplayclicked & menu button on pause, but seperating them  is better :)
        OnRetryClicked?.Invoke();
        SceneManager.LoadScene(0);
    }

    public void ToMainMenu()
    {
        SceneManager.LoadScene(1);
    }
}
