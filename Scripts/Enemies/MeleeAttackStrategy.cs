using UnityEngine;

public class MeleeAttackStrategy : IAttackStrategy
{
    private readonly int _damage;
    private readonly float _knockbackForce;

    public float AttackRange { get; }
    public float AttackCooldown { get; }

    public MeleeAttackStrategy(int damage, float range, float cooldown, float knockbackForce)
    {
        _damage = damage;
        AttackRange = range;
        AttackCooldown = cooldown;
        _knockbackForce = knockbackForce;
    }

    public void ExecuteAttack(Transform attacker, Transform target)
    {
        if (target.TryGetComponent<IDamageable>(out var damageable))
        {
            damageable.TakeDamage(_damage);
        }

        if (target.TryGetComponent<IKnockbackable>(out var knockbackable))
        {
            float dirX = Mathf.Sign(target.position.x - attacker.position.x);
            knockbackable.ApplyKnockback(new Vector2(dirX, 0f), _knockbackForce);
        }
    }
}