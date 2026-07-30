using System;
using System.Collections.Generic;
using UnityEngine;


public class PlayerPocket : MonoBehaviour
{
    public static PlayerPocket instance { get; private set; }

    public static event Action OnItemPicked;
    public static event Action OnItemRemoved;

    [SerializeField]
    public List<ItemScriptableObject> items = new List<ItemScriptableObject>(); 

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
    public void CraftItem(CureScriptableObject item) 
    { 
        RemoveItem();
        RemoveItem();
        AddCure(item);
    }

    public void AddItem(ItemScriptableObject item)
    {
        if(item != null)
        {
            items.Add(item);
            OnItemPicked?.Invoke();
        }
    }

    public void AddCure(CureScriptableObject item)
    {
        if(item != null)
        {
            items.Add(item);
            OnItemPicked?.Invoke();
        }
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
        OnItemRemoved?.Invoke();
    }

    public void RemoveSpecific(CureScriptableObject item)
    {
        if (items[0] == item)
        {
            items.RemoveAt(0);
            //items[0] = items[1]; // swapping items
            //items[1] = null;
        }
        else
        {
            items.RemoveAt(1);
        }
        OnItemRemoved?.Invoke();
    }

}
