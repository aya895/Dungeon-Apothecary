using UnityEngine;

public class Basket : MonoBehaviour, IInteractible
{

    public void interact()
    {
        DropItem();
    } 

    private void DropItem()
    {
        if(PlayerPocket.instance.items.Count > 0)
        {
            PlayerPocket.instance.RemoveItem();
        }
    }
    
}
