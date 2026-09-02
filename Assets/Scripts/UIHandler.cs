using TMPro;
using UnityEngine;

public class UIHandler : MonoBehaviour
{
    public GameObject[] hearts;
    public GameObject item0;
    public GameObject item1;
    public TextMeshProUGUI scoreText;
    private GameObject PauseScreen;
    private GameObject RecipeScreen;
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

        var currentHearts = HealthController.currentHearts;
        for (int i = 0; i < currentHearts; i++)
        {
            hearts[i].SetActive(true);
        }
    }

    private void OnEnable()
    {
        PlayerPocket.OnItemPicked += UpdateSlots;
        PlayerPocket.OnItemRemoved += RemoveSlots;
        Enemy.OnMonsterHealed += UpdateScore;
    }

    private void OnDisable()
    {
        PlayerPocket.OnItemPicked -= UpdateSlots;
        PlayerPocket.OnItemRemoved -= RemoveSlots;
        Enemy.OnMonsterHealed -= UpdateScore;
    }

    void Update()
    {
        var currentHearts = HealthController.currentHearts;
        if (currentHearts >= 0 && hearts != null && 
            hearts[currentHearts] != null)
        {
            hearts[currentHearts].SetActive(false);
        }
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

    }

    private void UpdateScore()
    {
        //scoreText.app
    }

    // pause screen buttons
    public void ResumeGame()
    {

    }

    public void ToMainMenu()
    {

    }
}
