using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    private IInteractible currentInteractible;
    private IDropable currentDrop;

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
        IInteractible interactible = collision.GetComponent<IInteractible>();
        IDropable dropable = collision.GetComponent<IDropable>();

        if (interactible != null && currentInteractible == null)
        {
            currentInteractible = interactible;
            currentInteractible.showInteractText();
        }

        if (dropable != null)
        {
            currentDrop = dropable;
            currentDrop.showDropText();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        IInteractible interactible = collision.GetComponent<IInteractible>();
        IDropable dropable = collision.GetComponent<IDropable>();

        if (interactible != null && interactible == currentInteractible)
        {
            currentInteractible.hideInteractText();
            currentInteractible = null;
        }

        if (dropable != null && dropable == currentDrop)
        {
            currentDrop.hideDropText();
            currentDrop = null;
        }
    }

    // Called by GameInputManager when E pressed
    public void interact()
    {
        if (currentInteractible != null)
        {
            currentInteractible.interact();
        }
    }

    // Called by GameInputManager when Q pressed
    public void drop()
    {
        if(currentDrop != null && currentDrop is Basket basket)
        {
            basket.dropItem();
        }
    }
}
