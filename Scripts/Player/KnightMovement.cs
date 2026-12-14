using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class KnightMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 6.6f;
    [SerializeField] private float _jumpForce = 6.8f;
    [SerializeField] private float _doubleJumpForce = 5.3f;
    [SerializeField] private float _groundRadius = 0.2f;
    [SerializeField] private float _jumpCooldown = 0.2f;
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private LayerMask _groundLayer;

    private Rigidbody2D _rb;
    private SpriteRenderer _sprite;
    private Animator _anim;
    private IInputSource _input;

    private bool _facingRight = true;
    private bool _canDoubleJump;
    private bool _isGrounded;
    private float _lastJump = -99f;

    public bool IsFacingRight => _facingRight;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _sprite = GetComponentInChildren<SpriteRenderer>();
        _anim = GetComponent<Animator>();
        _input = GetComponent<IInputSource>(); // Зависим от абстракции!
    }

    private void OnEnable()
    {
        if (_input != null) _input.OnJumpPressed += HandleJump;
    }

    private void OnDisable()
    {
        if (_input != null) _input.OnJumpPressed -= HandleJump;
    }

    private void Update()
    {
        float move = _input != null ? _input.Horizontal : 0f;
        _isGrounded = Physics2D.OverlapCircle(_groundCheck.position, _groundRadius, _groundLayer);

        if (_isGrounded) _canDoubleJump = true;

        _rb.linearVelocity = new Vector2(move * _moveSpeed, _rb.linearVelocity.y);

        if (_anim != null)
        {
            _anim.SetInteger("AnimState", _isGrounded && move != 0 ? 1 : 0);
            _anim.SetBool("Grounded", _isGrounded);
            _anim.SetFloat("AirSpeedY", _rb.linearVelocity.y);
        }

        if (move != 0 && (move > 0) != _facingRight)
        {
            _facingRight = !_facingRight;
            if (_sprite != null) _sprite.flipX = !_facingRight;
        }
    }

    private void HandleJump()
    {
        if (Time.time - _lastJump < _jumpCooldown) return;

        if (_isGrounded)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpForce);
            _lastJump = Time.time;
            _anim?.SetTrigger("Jump");
        }
        else if (_canDoubleJump)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _doubleJumpForce);
            _canDoubleJump = false;
            _lastJump = Time.time;
            _anim?.SetTrigger("Jump");
        }
    }
}