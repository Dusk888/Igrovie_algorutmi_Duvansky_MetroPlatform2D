using System;

public interface IInputSource
{
    float Horizontal { get; }
    event Action OnJumpPressed;
    event Action OnDodgePressed;
    event Action OnAttackPressed;
    event Action<bool> OnBlockChanged;
}