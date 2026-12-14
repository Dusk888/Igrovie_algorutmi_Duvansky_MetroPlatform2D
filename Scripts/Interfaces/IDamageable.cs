using System;

public interface IDamageable
{
    int CurrentHealth { get; }
    int MaxHealth { get; }
    event Action<int, int> OnHealthChanged; // (текущее, макс)
    event Action OnDied;
    void TakeDamage(int amount);
}