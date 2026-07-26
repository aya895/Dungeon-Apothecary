using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private IInteractible currentInteractible;

    private void OnEnable()
    {
        GameInputManager.OnInteract += interact;
        GameInputManager.OnDrop += drop;
    }

    private void OnDisable()
    {
        GameInputManager.OnInteract -= interact;
        GameInputManager.OnDrop -= drop;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // press E to interact text + basket exception
        IInteractible interactible = collision.GetComponent<IInteractible>();

        if (interactible != null)
        {
            currentInteractible = interactible;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // pressinteract text empty/inactive
        IInteractible interactible = collision.GetComponent<IInteractible>();

        if (interactible != null && interactible == currentInteractible)
        {
            currentInteractible = null;
        }
    }

    // Called by GameInputManager when E or Q pressed
    public void interact()
    {
        Debug.Log("Player interaction works");
        if (currentInteractible != null)
        {
            currentInteractible.interact();
        }
    }

    public void drop()
    {
        if(currentInteractible is Basket basket)
        {
            basket.interact();
        }
    }
}
