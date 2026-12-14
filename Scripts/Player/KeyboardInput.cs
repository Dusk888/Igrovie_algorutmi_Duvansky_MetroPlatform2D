using System;
using UnityEngine;

public class KeyboardInput : MonoBehaviour, IInputSource
{
    public float Horizontal { get; private set; }
    public event Action OnJumpPressed;
    public event Action OnDodgePressed;
    public event Action OnAttackPressed;
    public event Action<bool> OnBlockChanged;

    private void Update()
    {
        Horizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump"))
            OnJumpPressed?.Invoke();

        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
            OnDodgePressed?.Invoke();

        if (Input.GetMouseButtonDown(0))
            OnAttackPressed?.Invoke();

        if (Input.GetMouseButtonDown(1))
            OnBlockChanged?.Invoke(true);
        else if (Input.GetMouseButtonUp(1))
            OnBlockChanged?.Invoke(false);
    }
}