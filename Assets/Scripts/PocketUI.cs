using UnityEngine;

public class PocketUI : MonoBehaviour
{
    private SpriteRenderer renderer0;
    private SpriteRenderer renderer1;

    void Start()
    {
        Transform transform0 = transform.Find("Slot_Index0/Item_Index0");
        Transform transform1 = transform.Find("Slot_Index1/Item_Index1");

        if (transform0 != null)
        {
            renderer0 = transform0.GetComponent<SpriteRenderer>();
        }
        if (transform1 != null)
        {
            renderer1 = transform1.GetComponent<SpriteRenderer>();
        }
        renderer0.sprite = null;
        renderer1.sprite = null;
    }

    private void OnEnable()
    {
        PlayerPocket.OnItemPicked += UpdateSlots;
        PlayerPocket.OnItemRemoved += RemoveSlots;
    }

    private void OnDisable()
    {
        PlayerPocket.OnItemPicked -= UpdateSlots;
        PlayerPocket.OnItemRemoved -= RemoveSlots;
    }

    //void Update()
    //{
        //if (PlayerPocket.instance != null && PlayerPocket.instance.items.Count > 0)
        //{
            //    if (PlayerPocket.instance.items[0] != null)
            //    {
            //        renderer0.sprite = slot0.sprite;
            //        //renderer0.enabled = true;
            //    }
            //    else
            //    {
            //        renderer0.sprite = null;
            //        //renderer0.enabled = false;
            //    }
            //    if (PlayerPocket.instance.items.Count > 1 && PlayerPocket.instance.items[1] != null)
            //    {
            //        renderer1.sprite = slot1.sprite;
            //        //renderer1.enabled = true;
            //    }
            //    else
            //    {
            //        renderer1.sprite = null;
            //        //renderer1.enabled = false;
            //    }
        //}

    //}

    private void UpdateSlots()
    {
        if(PlayerPocket.instance != null)
        {
            var items = PlayerPocket.instance.items;
            if(items.Count < 2)
            {
                renderer0.sprite = items[0].sprite;
                renderer1.sprite = null;
            }
            else
            {
                renderer0.sprite = items[0].sprite;
                renderer1.sprite = items[1].sprite;
            }
        }       
    }

    private void RemoveSlots()
    {
        if (PlayerPocket.instance != null)
        {
            var items = PlayerPocket.instance.items;
            if (items.Count > 0) { 
                renderer0.sprite = items[0].sprite;
                renderer1.sprite = null;
            }
            else
            {
                renderer0.sprite = null;
                renderer1.sprite = null;
            }
        }
    }
}
