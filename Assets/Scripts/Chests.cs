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
    public GameObject interactText { get; set; }
    [SerializeField] private ChestType type;
    [SerializeField] private ItemScriptableObject ingredient;
    [SerializeField] private GameObject floatingSprite;
    [SerializeField] private Slider fillSlider;
    private Animator animator;

    private bool refilled = true;
    private float refillTime = 4f;

    void Start()
    {
        animator = GetComponent<Animator>();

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
        if(!refilled && fillSlider != null && fillSlider.value < fillSlider.maxValue)
        {
            fillSlider.value += Time.deltaTime;
        }
    }

    public void interact() { 
        if(refilled)
        {
            var pocket = PlayerPocket.instance;
            if (pocket != null && pocket.items.Count < 2)
            {
                if (ingredient != null)
                {
                    pocket.AddItem(ingredient);
                    refilled = false;
                    StartCoroutine(RefillTime(refillTime));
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
        if (fillSlider != null)
        {
            fillSlider.maxValue = time;
            fillSlider.value = 0f;
            fillSlider.gameObject.SetActive(true);
        }
        animator.SetBool("Open", true);

        yield return new WaitForSeconds(time);

        refilled = true;
        animator.SetBool("Open", false);
        fillSlider.gameObject.SetActive(false);
        floatingSprite.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
    }
}
