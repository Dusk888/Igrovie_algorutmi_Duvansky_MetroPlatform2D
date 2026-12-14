using UnityEngine;

public class MovingSawTrap : TrapBase
{
    [Header("Saw Movement")]
    [SerializeField] private Vector2 _moveOffset = new Vector2(3f, 0f);
    [SerializeField] private float _moveSpeed = 2f;
    [SerializeField] private float _rotateSpeed = 360f;

    private Vector3 _startPos;

    private void Awake()
    {
        _startPos = transform.position;
    }

    protected override void UpdateTrapBehavior()
    {
        // Вращение пилы
        transform.Rotate(0f, 0f, _rotateSpeed * Time.deltaTime);

        // Плавное движение туда-сюда
        float t = Mathf.PingPong(Time.time * _moveSpeed, 1f);
        transform.position = _startPos + (Vector3)(_moveOffset * t);
    }
}