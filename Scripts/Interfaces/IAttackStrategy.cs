using UnityEngine;

public interface IAttackStrategy
{
    float AttackRange { get; }
    float AttackCooldown { get; }
    void ExecuteAttack(Transform attacker, Transform target);
}