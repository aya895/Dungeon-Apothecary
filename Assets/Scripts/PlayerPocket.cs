using System.Collections.Generic;
using UnityEngine;

public class PlayerPocket : MonoBehaviour
{
    [SerializeField]
    public List<ItemScriptableObject> items = new List<ItemScriptableObject>(); 
    public static PlayerPocket instance; 

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    public void AddItem(ItemScriptableObject item)
    {
        items.Add(item);
    }

    public void RemoveItem() 
    {
        if (items == null || items.Count == 0) return;

        if (items.Count == 2 && items[1] != null)
        {
            items.RemoveAt(1);
        }
        else
        {
            items.RemoveAt(0);
        }
    }
}
