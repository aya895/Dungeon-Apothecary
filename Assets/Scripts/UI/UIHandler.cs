using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIHandler : MonoBehaviour
{
    [Header("Screens")]
    [SerializeField] private GameObject pauseScreen;
    [SerializeField] private GameObject recipeScreen;

    [Header("Hearts")]
    public GameObject[] hearts;

    [Header("Text")]
    public TextMeshProUGUI scoreText;

    [Header("Items")]
    public GameObject item0;
    public GameObject item1;

    private SpriteRenderer renderer0;
    private SpriteRenderer  renderer1;


    void Start()
    {
        if (item0 != null)
        {
            renderer0 = item0.GetComponent<SpriteRenderer>();
        }

        if (item1 != null)
        {
            renderer1 = item1.GetComponent<SpriteRenderer>();
        }

        if (renderer0 != null)
        {
            renderer0.sprite = null;
        }

        if (renderer1 != null)
        {
            renderer1.sprite = null;
        }

        UpdateHearts();
        UpdateScore(GameManager.Instance.monstersHealed);
        pauseScreen.SetActive(false);
        recipeScreen.SetActive(false);
    }

    private void OnEnable()
    {
        PlayerPocket.OnItemPicked += UpdateSlots;
        PlayerPocket.OnItemRemoved += RemoveSlots;
        GameManager.OnScoreChanged += UpdateScore;
        HealthController.OnHealthChanged += UpdateHearts;
        GameInputManager.OnPausePressed += TogglePauseScreen;
        GameInputManager.OnRecipePressed += ToggleRecipeMenu;
    }

    private void OnDisable()
    {
        PlayerPocket.OnItemPicked -= UpdateSlots;
        PlayerPocket.OnItemRemoved -= RemoveSlots;
        GameManager.OnScoreChanged -= UpdateScore;
        HealthController.OnHealthChanged -= UpdateHearts;
        GameInputManager.OnPausePressed -= TogglePauseScreen;
        GameInputManager.OnRecipePressed -= ToggleRecipeMenu;
    }

    private void UpdateSlots()
    {
        if (PlayerPocket.instance != null)
        {
            var items = PlayerPocket.instance.items;

            if (items.Count == 1)
            {
                if (renderer0 != null) // lots of null checks for any fallback :/
                {
                    renderer0.sprite = items[0].sprite;
                }
                if (renderer1 != null)
                {
                    renderer1.sprite = null;
                }
            }
            else if (items.Count >= 2)
            {
                if (renderer0 != null)
                {
                    renderer0.sprite = items[0].sprite;
                }
                if (renderer1 != null)
                {
                    renderer1.sprite = items[1].sprite;
                }
            }
        }
    }

    private void RemoveSlots()
    {
        if (PlayerPocket.instance != null)
        {
            var items = PlayerPocket.instance.items;

            if (items.Count > 0)
            {
                if (renderer0 != null)
                {
                    renderer0.sprite = items[0].sprite;
                }
                if (renderer1 != null) 
                {
                    renderer1.sprite = null;
                }
            }
            else
            {
                if (renderer0 != null) 
                {
                    renderer0.sprite = null;
                }
                if (renderer1 != null) 
                {
                    renderer1.sprite = null;
                }
            }
        }
    }

    private void UpdateHearts()
    {
        var currentHearts = HealthController.currentHearts;
        for(int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null && i < currentHearts)
            {
                hearts[i].SetActive(true);
            }
            else
            {
                hearts[i].SetActive(false);
            }
        }
    }

    private void UpdateScore(int score)
    {
        if(scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }

    private void TogglePauseScreen()
    {
        if (pauseScreen != null)
        {
            bool active = pauseScreen.activeSelf;
            if (recipeScreen != null && recipeScreen.activeSelf)
            {
                recipeScreen.SetActive(false);
            }
            pauseScreen.SetActive(!active);
            AudioManager.Instance.PlaySound(AudioManager.Instance.pageFlip, 0.7f);
            if (active)
            {
                Time.timeScale = 1f;
            }
            else
            {
                AudioManager.Instance.StopFootsteps();
                Time.timeScale = 0f;
            }
        }
    }

    private void ToggleRecipeMenu()
    {
        if (recipeScreen != null)
        {
            if (pauseScreen != null && pauseScreen.activeSelf) return; // dont open recipe menu if game is paused

            bool active = recipeScreen.activeSelf;
            recipeScreen.SetActive(!active);
            AudioManager.Instance.PlaySound(AudioManager.Instance.pageFlip, 0.7f);
            if (active)
            {
                Time.timeScale = 1f;
            }
            else
            {
                AudioManager.Instance.StopFootsteps();
                Time.timeScale = 0f;
            }
        }
    }

    // pause screen buttons
    public void ResumeGame()
    {
        if (pauseScreen != null)
        {
            pauseScreen.SetActive(false); 
        }
        if (recipeScreen != null)
        {
            recipeScreen.SetActive(false);
        }
        Time.timeScale = 1f;
        AudioManager.Instance.PlaySound(AudioManager.Instance.buttonClick);
    }

    public void ToMainMenu()
    {
        Time.timeScale = 1f; // reset if fallback happened 
        AudioManager.Instance.PlaySound(AudioManager.Instance.buttonClick);
        SceneManager.LoadScene(0);
    }
}
