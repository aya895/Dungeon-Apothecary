using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public static event Action OnRetryClicked;
    [SerializeField] private TextMeshProUGUI scoreText;

    void Start()
    {
        ShowScore();
    }

    public void ShowScore()
    {
        if(scoreText != null)
        {
            scoreText.text = "Score: " + GameManager.Instance.monstersHealed.ToString() +
                "\nHigh Score: " + GameManager.Instance.LoadHighScore();
        }
    }

    public void RetryClicked()
    {
        //almost same as onplayclicked & menu button on pause, but seperating them  is better :)
        OnRetryClicked?.Invoke();
        AudioManager.Instance.PlaySound(AudioManager.Instance.buttonClick);
        SceneManager.LoadScene(1);
    }

    public void ToMainMenu()
    {
        AudioManager.Instance.PlaySound(AudioManager.Instance.buttonClick);
        SceneManager.LoadScene(0);
    }
}
