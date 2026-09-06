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
            // if pocket has apple and blue potion then craft frost remedy & add to pocket 
            CheckIngredients(apple, bluePotion, frostRemedy);
            //if (pocket.items.Any(i => i && i.name == apple.name) &&
            //    pocket.items.Any(i => i && i.name == bluePotion.name) &&
            //    apple != null && bluePotion != null)
            //{
            //    if (frostRemedy != null)
            //    {
            //        pocket.CraftItem(frostRemedy);
            //        animator.SetTrigger("Craft");
            //    }
            //}

                // if pocket has pear and orange potion then craft ember tonic & add to pocket 
            CheckIngredients(pear, orangePotion, emberTonic);
            //else if (pocket.items.Any(i => i && i.name == pear.name) &&
            //        pocket.items.Any(i => i && i.name == orangePotion.name) &&
            //        pear != null && orangePotion != null)
            //{
            //    if (emberTonic != null)
            //    {
            //        pocket.CraftItem(emberTonic);
            //        animator.SetTrigger("Craft");
            //    }
            //}

            // if pocket has blue potion and orange potion then craft arcane elixir & add to pocket 
            CheckIngredients(bluePotion, orangePotion, arcaneElixir);
            //else if (pocket.items.Any(i => i && i.name == bluePotion.name) &&
            //        pocket.items.Any(i => i && i.name == orangePotion.name) &&
            //        orangePotion != null && bluePotion != null)
            //{
            //    if (arcaneElixir != null)
            //    {
            //        pocket.CraftItem(arcaneElixir);
            //        animator.SetTrigger("Craft");
            //    }
            //}
        }
    }

    private void CheckIngredients(ItemScriptableObject item1, ItemScriptableObject item2,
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
}
