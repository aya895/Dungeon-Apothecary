using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;


#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuUIHandler : MonoBehaviour
{
    public static event Action OnPlayClicked;

    [SerializeField] private GameObject controlsScreen;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private Button musicButton;

    public List<Sprite> volumeImages;

    private void OnEnable()
    {
        GameManager.OnHighScoreChanged += UpdateHighScore;
    }
    private void OnDisable()
    {
        GameManager.OnHighScoreChanged -= UpdateHighScore;
    }

    void Awake()
    {
        if(GameManager.Instance != null)
        {
            int highScore = GameManager.Instance.LoadHighScore();
            UpdateHighScore(highScore);
        }
        controlsScreen.SetActive(false);
        //musicButton.image.sprite = volumeImages[0];
        // AudioManager.Instance.SetVolume(true);
    }

    public void PlayClicked()
    {
        OnPlayClicked?.Invoke();
        SceneManager.LoadScene(0);
    }

    public void QuitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    public void ControlsClicked()
    {
        if (controlsScreen != null)
        {
            bool active = controlsScreen.activeSelf;
            controlsScreen.SetActive(!active);
        }
    }

    public void VolumeClicked()
    {
        // Toggle volume on/off and update the UI images accordingly
        if (volumeImages != null && musicButton != null)
        {
            //bool isMuted = AudioManager.Instance.IsMuted();
            //if(isMuted)
            //{
            //    //play audio
            //    musicButton.image.sprite = volumeImages[0];
            //}
            //else
            //{
            //    // mute audio
            //    musicButton.image.sprite = volumeImages[1];
            //}
        }
    }

    // Loadس  high score from GameManager
    private void UpdateHighScore(int highScore)
    {
        if (highScoreText != null)
        {
            highScoreText.text = "High Score: " + highScore.ToString();
        }
    }
}
