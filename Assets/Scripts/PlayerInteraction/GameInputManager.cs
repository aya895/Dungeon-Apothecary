using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class GameInputManager : MonoBehaviour
{
    public static GameInputManager Instance { get; private set; }
    private MyInteract interact;

    public static event Action OnInteract;
    public static event Action OnDrop;


    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        interact = new MyInteract();
    }

    private void OnEnable()
    {
        interact.Enable();
        interact.PlayerInteract.Interact.performed += InteractPerformed;
        interact.PlayerDropItem.DropItem.performed += DropPerformed;
    }

    private void OnDisable()
    {
        interact.PlayerInteract.Interact.performed -= InteractPerformed;
        interact.PlayerDropItem.DropItem.performed -= DropPerformed;
        interact.Disable();
    }

    private void InteractPerformed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnInteract?.Invoke();
        }
    }
    private void DropPerformed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnDrop?.Invoke();
        }
    }

}
