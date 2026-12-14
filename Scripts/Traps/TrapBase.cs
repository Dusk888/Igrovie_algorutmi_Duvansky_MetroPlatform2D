using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public abstract class TrapBase : MonoBehaviour
{
    [SerializeField] protected int _damage = 1;
    [SerializeField] protected float _knockbackForce = 6f;
    [SerializeField] protected float _hitCooldown = 0.8f;

    private float _nextHitTime;

    protected virtual void Reset()
    {
        // Автоматически делаем коллайдер триггером при добавлении на объект
        GetComponent<Collider2D>().isTrigger = true;
    }

    protected virtual void Update()
    {
        UpdateTrapBehavior();
    }

    // Шаблонный метод для поведения конкретной ловушки (движение, вращение и т.д.)
    protected abstract void UpdateTrapBehavior();

    private void OnTriggerStay2D(Collider2D other)
    {
        if (Time.time < _nextHitTime) return;

        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            _nextHitTime = Time.time + _hitCooldown;
            damageable.TakeDamage(_damage);

            if (other.TryGetComponent<IKnockbackable>(out var knockbackable))
            {
                Vector2 dir = (other.transform.position - transform.position).normalized;
                if (dir.sqrMagnitude < 0.01f) dir = Vector2.up;
                knockbackable.ApplyKnockback(dir, _knockbackForce);
            }

            OnTrapTriggered(other.gameObject);
        }
    }

    protected virtual void OnTrapTriggered(GameObject victim) { }
}