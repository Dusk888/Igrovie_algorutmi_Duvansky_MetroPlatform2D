using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public abstract class EnemyBase : MonoBehaviour
{
    [Header("Movement & Detection")]
    [SerializeField] protected float _speed = 1.5f;
    [SerializeField] protected float _detectRange = 6f;

    [Header("Combat")]
    [SerializeField] protected int _damage = 1;
    [SerializeField] protected float _attackRange = 1f;
    [SerializeField] protected float _attackCooldown = 1f;
    [SerializeField] protected float _knockback = 5f;

    protected Rigidbody2D _rb;
    protected Animator _anim;
    protected Transform _player;
    protected Vector3 _baseScale;
    protected IAttackStrategy _attackStrategy;
    protected IDamageable _health;

    private float _nextAttackTime;

    protected virtual void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();
        _health = GetComponent<IDamageable>();
        _baseScale = transform.localScale;
        _attackStrategy = CreateAttackStrategy();
    }

    protected virtual void OnEnable()
    {
        if (_health != null) _health.OnDied += HandleDeath;
    }

    protected virtual void OnDisable()
    {
        if (_health != null) _health.OnDied -= HandleDeath;
    }

    protected virtual void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) _player = playerObj.transform;
    }

    protected abstract IAttackStrategy CreateAttackStrategy();

    protected virtual void Update()
    {
        if (_player == null || _attackStrategy == null) return;

        float dx = _player.position.x - transform.position.x;
        float dist = Vector2.Distance(transform.position, _player.position);
        bool see = dist <= _detectRange;
        bool inRange = see && dist <= _attackStrategy.AttackRange;

        _rb.linearVelocity = (see && !inRange)
            ? new Vector2(Mathf.Sign(dx) * _speed, _rb.linearVelocity.y)
            : new Vector2(0f, _rb.linearVelocity.y);

        if (see)
        {
            float facing = dx > 0 ? 1f : -1f;
            transform.localScale = new Vector3(_baseScale.x * facing, _baseScale.y, _baseScale.z);
        }

        if (_anim != null)
        {
            _anim.SetBool("Walk", see && !inRange);
            _anim.SetBool("Attack", inRange);
        }

        if (inRange && Time.time >= _nextAttackTime)
        {
            _nextAttackTime = Time.time + _attackStrategy.AttackCooldown;
            _attackStrategy.ExecuteAttack(transform, _player);
        }
    }

    protected virtual void HandleDeath()
    {
        Destroy(gameObject);
    }
}