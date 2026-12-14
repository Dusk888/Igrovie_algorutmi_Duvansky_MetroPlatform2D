using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class KnightDodge : MonoBehaviour
{
    [SerializeField] private float _dodgeSpeed = 10f;
    [SerializeField] private float _dodgeDuration = 0.35f;

    private Animator _anim;
    private Rigidbody2D _rb;
    private IInputSource _input;
    private KnightMovement _movement;
    private Health _health;

    private float _dodgeTimer;
    private bool _isDodging;

    public bool IsDodging => _isDodging;

    private void Awake()
    {
        _anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        _input = GetComponent<IInputSource>();
        _movement = GetComponent<KnightMovement>();
        _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (_input != null) _input.OnDodgePressed += StartDodge;
    }

    private void OnDisable()
    {
        if (_input != null) _input.OnDodgePressed -= StartDodge;
    }

    private void Update()
    {
        if (!_isDodging) return;

        _dodgeTimer -= Time.deltaTime;
        if (_dodgeTimer <= 0f)
        {
            _isDodging = false;
            if (_health != null) _health.IsInvulnerable = false;
        }
    }

    private void StartDodge()
    {
        if (_isDodging) return;

        _anim?.SetTrigger("Roll");

        float dir = (_movement != null && !_movement.IsFacingRight) ? -1f : 1f;
        _rb.linearVelocity = new Vector2(dir * _dodgeSpeed, _rb.linearVelocity.y);

        _dodgeTimer = _dodgeDuration;
        _isDodging = true;
        if (_health != null) _health.IsInvulnerable = true;
    }
}