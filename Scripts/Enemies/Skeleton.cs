public class Skeleton : EnemyBase
{
    protected override IAttackStrategy CreateAttackStrategy()
    {
        // Скелет бьет медленнее, но сильнее отбрасывает
        return new MeleeAttackStrategy(_damage, _attackRange, _attackCooldown, _knockback);
    }
}