using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public enum ChestType
{
    Pear,
    Apple,
    BluePotion,
    OrangePotion,
}

public class Chests : MonoBehaviour, IInteractible
{
    public ChestType type;
    public ItemScriptableObject ingredient;
    public GameObject interactText { get; set; }
    public GameObject floatingSprite;
    public Slider fillSlider;

    private SpriteRenderer renderer; // temporary till chest animation is made :)
    public Sprite openChest;
    public Sprite original;
    private bool refilled = true;
    private float refillTime = 4f;

    void Start()
    {
        renderer = GetComponent<SpriteRenderer>();

        Transform textTransform = transform.Find("Canvas/InteractText");
        if (textTransform != null)
        {
            interactText = textTransform.gameObject;
            interactText.SetActive(false);
        }

        if(fillSlider != null)
        {
            fillSlider.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if(!refilled && 
            fillSlider != null && fillSlider.value < fillSlider.maxValue)
        {
            fillSlider.value += Time.deltaTime;
        }
    }

    public void interact() { 
        if(refilled)
        {
            if (PlayerPocket.instance != null)
            {
                if (PlayerPocket.instance.items.Count < 2)
                {
                    PlayerPocket.instance.AddItem(ingredient);
                    refilled = false;
                    StartCoroutine(RefillTime(refillTime));
                }
                else
                {
                    Debug.Log("Player Pocket full!");
                }
            }
        }
    }

    public void showInteractText()
    {
        interactText.SetActive(true);
    }

    public void hideInteractText()
    {
        interactText.SetActive(false);
    }


    private IEnumerator RefillTime(float time)
    {
        floatingSprite.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.2f);
        //fillSlider.gameObject.SetActive(true);
        //fillSlider.value = 0;
        if (fillSlider != null)
        {
            fillSlider.maxValue = time;
            fillSlider.value = 0f;
            fillSlider.gameObject.SetActive(true);
        }
        renderer.sprite = openChest;
        yield return new WaitForSeconds(time);

        refilled = true;
        renderer.sprite = original;
        fillSlider.gameObject.SetActive(false);
        floatingSprite.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
    }
}
