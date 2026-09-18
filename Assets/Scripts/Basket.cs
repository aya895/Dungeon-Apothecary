using UnityEngine;

public class Basket : MonoBehaviour, IDropable
{
    public GameObject dropText { get; set; }

    void Start()
    {
        Transform textTransform = transform.Find("Canvas/InteractText");
        if (textTransform != null)
        {
            dropText = textTransform.gameObject;
            dropText.SetActive(false);
        }
    }

    public void dropItem()
    {
        var pocket = PlayerPocket.instance;
        if (pocket.items.Count > 0)
        {
            pocket.RemoveItem();
            AudioManager.Instance.PlaySound(AudioManager.Instance.itemDropped, 0.7f);
        }
    }

    public void showDropText()
    {
        dropText.SetActive(true);
    }

    public void hideDropText()
    {
        dropText.SetActive(false);
    }

}
