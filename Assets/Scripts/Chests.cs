using UnityEngine;
using System.Collections;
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
    private SpriteRenderer renderer; // temporary till chest animation is made :)
    public Sprite openChest;
    public Sprite original;
    private bool refilled = true;
    private float refillTime = 4f;

    void Start()
    {
        renderer = GetComponent<SpriteRenderer>();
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
    private IEnumerator RefillTime(float i)
    {
        renderer.sprite = openChest;
        yield return new WaitForSeconds(i);
        refilled = true;
        renderer.sprite = original;
    }
}
