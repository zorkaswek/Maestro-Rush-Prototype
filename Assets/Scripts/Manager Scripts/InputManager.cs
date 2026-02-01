using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Manager for switching between action maps
/// </summary>
public class InputManager : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput;

    public void SwitchToGameplay()
    {
        if (playerInput == null) return;

        playerInput.SwitchCurrentActionMap("Player");
        
        // Lock cursor for FPS
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SwitchToUI()
    {
        if (playerInput == null) return;

        playerInput.SwitchCurrentActionMap("UI");
        
        // Unlock cursor for clicking
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}