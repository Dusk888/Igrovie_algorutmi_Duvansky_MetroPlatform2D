using UnityEngine;

public class KnightCombat : MonoBehaviour
{
    [SerializeField] private int _attackDamage = 1;
    [SerializeField] private float _attackRange = 1.3f;
    [SerializeField] private float _attackCooldown = 0.4f;
    [SerializeField] private LayerMask _enemyLayer;

    private Animator _anim;
    private IInputSource _input;
    private KnightMovement _movement;
    private Health _health;
    private float _nextAttackTime;
    private int _currentAttack = 1;

    private void Awake()
    {
        _anim = GetComponent<Animator>();
        _input = GetComponent<IInputSource>();
        _movement = GetComponent<KnightMovement>();
        _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (_input != null)
        {
            _input.OnAttackPressed += HandleAttack;
            _input.OnBlockChanged += HandleBlock;
        }
    }

    private void OnDisable()
    {
        if (_input != null)
        {
            _input.OnAttackPressed -= HandleAttack;
            _input.OnBlockChanged -= HandleBlock;
        }
    }

    private void HandleAttack()
    {
        if (Time.time < _nextAttackTime) return;
        _nextAttackTime = Time.time + _attackCooldown;

        _anim?.SetTrigger("Attack" + _currentAttack);
        _currentAttack = _currentAttack >= 3 ? 1 : _currentAttack + 1;

        float dir = (_movement != null && !_movement.IsFacingRight) ? -1f : 1f;
        Vector2 hitOrigin = (Vector2)transform.position + new Vector2(dir * 0.8f, 0.5f);

        Collider2D[] hits = Physics2D.OverlapCircleAll(hitOrigin, _attackRange, _enemyLayer);
        foreach (var hit in hits)
        {
            if (hit.gameObject == gameObject) continue;
            if (hit.TryGetComponent<IDamageable>(out var target))
            {
                target.TakeDamage(_attackDamage);
            }
        }
    }

    private void HandleBlock(bool isBlocking)
    {
        if (isBlocking)
            _anim?.SetTrigger("Block");

        _anim?.SetBool("IdleBlock", isBlocking);

        if (_health != null)
            _health.IsInvulnerable = isBlocking;
    }
}