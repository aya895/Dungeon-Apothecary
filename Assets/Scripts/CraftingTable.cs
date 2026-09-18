using System.Linq;
using UnityEngine;

public class CraftingTable : MonoBehaviour, IInteractible
{
    [Header ("ingredients")]
    [SerializeField] private ItemScriptableObject apple;
    [SerializeField] private ItemScriptableObject pear;
    [SerializeField] private ItemScriptableObject bluePotion;
    [SerializeField] private ItemScriptableObject orangePotion;

    [Header ("Cures")]
    [SerializeField] private CureScriptableObject frostRemedy;
    [SerializeField] private CureScriptableObject arcaneElixir;
    [SerializeField] private CureScriptableObject emberTonic;

    public GameObject interactText { get; set; }
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator> ();

        Transform textTransform = transform.Find("Canvas/InteractText");
        if (textTransform != null)
        {
            interactText = textTransform.gameObject;
            interactText.SetActive(false);
        }
    }

    public void interact()
    {
        var pocket = PlayerPocket.instance;
        if (pocket != null)
        {
            // if pocket has apple and blue potion --> craft frost remedy & add to pocket 
            if (CheckIngredients(apple, bluePotion, frostRemedy)) return;

            // if pocket has pear and orange potion --> craft ember tonic & add to pocket 
            if (CheckIngredients(pear, orangePotion, emberTonic)) return;

            // if pocket has blue potion and orange potion --> craft arcane elixir & add to pocket 
            if (CheckIngredients(bluePotion, orangePotion, arcaneElixir)) return;

            if (AudioManager.Instance != null && AudioManager.Instance.wrongCure != null)
            {
                AudioManager.Instance.PlaySound(AudioManager.Instance.wrongCure, 0.8f);
            }
        }
    }

    private bool CheckIngredients(ItemScriptableObject item1, ItemScriptableObject item2,
        CureScriptableObject cure)
    {
        var pocket = PlayerPocket.instance;
        if (pocket != null)
        {
            if (pocket.items.Any(i => i && i.name == item1.name) &&
                pocket.items.Any(i => i && i.name == item2.name) &&
                item1 != null && item2 != null)
            {
                if (cure != null)
                {
                    pocket.CraftItem(cure);
                    animator.SetTrigger("Craft");
                    if (AudioManager.Instance != null && AudioManager.Instance.tableCraft != null)
                    {
                        AudioManager.Instance.PlaySound(AudioManager.Instance.tableCraft);
                    }
                    return true;
                }
            }          
        }
        return false;
    }

    public void showInteractText()
    {
        interactText.SetActive(true);
    }

    public void hideInteractText()
    {
        interactText.SetActive(false);
    }
}
