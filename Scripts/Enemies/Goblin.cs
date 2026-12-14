public class Goblin : EnemyBase
{
    protected override IAttackStrategy CreateAttackStrategy()
    {
        // Гоблин-вор атакует в 1.5 раза чаще, но слабее отбрасывает
        return new MeleeAttackStrategy(_damage, _attackRange * 0.9f, _attackCooldown * 0.65f, _knockback * 0.5f);
    }
}