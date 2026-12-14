using System;
using UnityEngine;
public class Health : MonoBehaviour, IDamageable{
    [SerializeField] private int _maxHealth = 3;
    private int _currentHealth;
    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;
    public bool IsInvulnerable { get; set; }
    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    private void Awake(){
        _currentHealth = _maxHealth;
    }
    private void Start(){
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }
    public void TakeDamage(int amount){
        if (IsInvulnerable || amount <= 0 || _currentHealth <= 0) return;

        _currentHealth = Mathf.Max(0, _currentHealth - amount);
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        if (_currentHealth == 0){
            OnDied?.Invoke();
        }}
}