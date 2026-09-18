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

    [Header("Screens")]
    [SerializeField] private GameObject controlsScreen;

    [Header("Text")]
    [SerializeField] private TextMeshProUGUI highScoreText;

    [Header("Music button")]
    [SerializeField] private Button musicButton;
    [SerializeField] private Image musicButtonImage;
    [SerializeField] private List<Sprite> volumeImages;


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
    }

    void Start()
    {
        musicButtonImage.sprite = volumeImages[0];
        AudioManager.Instance.PlayMusic();
    }

    public void PlayClicked()
    {
        OnPlayClicked?.Invoke();
        SceneManager.LoadScene(1);
        AudioManager.Instance.MuteMusic();
        AudioManager.Instance.PlaySound(AudioManager.Instance.buttonClick);
    }

    public void QuitClicked()
    {
        AudioManager.Instance.PlaySound(AudioManager.Instance.buttonClick);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    public void ControlsClicked()
    {
        AudioManager.Instance.PlaySound(AudioManager.Instance.buttonClick);
        if (controlsScreen != null)
        {
            bool active = controlsScreen.activeSelf;
            controlsScreen.SetActive(!active);
            AudioManager.Instance.PlaySound(AudioManager.Instance.pageFlip, 0.7f);
        }
    }

    public void VolumeClicked()
    {
        AudioManager.Instance.PlaySound(AudioManager.Instance.buttonClick);
        if (volumeImages != null && musicButtonImage != null)
        {
            bool isStopped = AudioManager.Instance.IsMusicStopped();
            if (isStopped && musicButtonImage != null)
            {
                //play audio
                musicButtonImage.sprite = volumeImages[0];
                AudioManager.Instance.ResumeMusic();
            }
            else
            {
                // mute audio
                musicButtonImage.sprite = volumeImages[1];
                AudioManager.Instance.stopMusic();
            }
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
