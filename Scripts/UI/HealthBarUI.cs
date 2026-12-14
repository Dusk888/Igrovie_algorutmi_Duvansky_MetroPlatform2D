using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Slider _healthSlider;
    [SerializeField] private GameObject _targetObject; // Объект с компонентом Health (например, KnightTolyan)

    private IDamageable _damageable;

    private void Awake()
    {
        if (_targetObject != null)
            _damageable = _targetObject.GetComponent<IDamageable>();
    }

    private void OnEnable()
    {
        if (_damageable != null)
            _damageable.OnHealthChanged += UpdateBar;
    }

    private void OnDisable()
    {
        if (_damageable != null)
            _damageable.OnHealthChanged -= UpdateBar;
    }

    private void UpdateBar(int current, int max)
    {
        if (_healthSlider != null && max > 0)
            _healthSlider.value = (float)current / max;
    }
}