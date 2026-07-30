using Unity.Properties;
using UnityEngine;

public interface IInteractible
{
    public void interact();
    public void showInteractText();
    public void hideInteractText();

    GameObject interactText { get; set; }
}
