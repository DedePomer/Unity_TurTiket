using System;
using UnityEngine;


[RequireComponent(typeof(PlayerInputController)), RequireComponent(typeof(PlayerVisual)), DisallowMultipleComponent]

public class PlayerController : MonoBehaviour
{
    public bool isRunning { get; private set; } = false;

    [SerializeField] private float maxSpeed = 5.0f;
    [SerializeField] private float minSpeeed = 0.1f;
    [SerializeField] private float acceleration = 5.0f;
    [SerializeField] private float deceleration = 10.0f;

    private Rigidbody2D _rigidbody2D;
    private PlayerInputController _inputController;

    public event Action<bool> RunningChanged;


    
    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _inputController = GetComponent<PlayerInputController>();
    }

    private void FixedUpdate()
    {
        Vector2 inputVector = _inputController.GetHorizantalMovement();

        MoveAxisX(inputVector);
        ChangeRunning(inputVector);
    }

    private void MoveAxisX(Vector2 inputVector)
    {
        if (inputVector.x != 0F)
        {
            float currentVelocity = _rigidbody2D.linearVelocity.x;
            float targetVelocity = inputVector.x * maxSpeed;
            Vector2 deltaVelocity = new Vector2(targetVelocity - currentVelocity, 0F);

            Vector2 accelerationVector = deltaVelocity.normalized * (acceleration * Time.fixedDeltaTime);
            if (accelerationVector.sqrMagnitude > deltaVelocity.sqrMagnitude)
            {
                accelerationVector = deltaVelocity;
            }

            _rigidbody2D.linearVelocity += accelerationVector;
            _rigidbody2D.linearVelocity = Vector2.ClampMagnitude(_rigidbody2D.linearVelocity, maxSpeed);
        }
        else if (_rigidbody2D.linearVelocity != Vector2.zero)
        {
            float currentVelocity = _rigidbody2D.linearVelocity.magnitude;
            float drop = deceleration * Time.fixedDeltaTime;

            if (drop >= currentVelocity)
            {
                _rigidbody2D.linearVelocity = Vector2.zero;
            }
            else
            {
                _rigidbody2D.linearVelocity -= _rigidbody2D.linearVelocity.normalized * drop;
            }
        }
    }
    private void ChangeRunning(Vector2 inputVector)
    {
        bool speedCondition = Mathf.Abs(inputVector.x) > minSpeeed;
        if (!isRunning && speedCondition)
        {
            isRunning = true;
            RunningChanged?.Invoke(isRunning);
        }
        else if (isRunning && !speedCondition)
        {
            isRunning = false;
            RunningChanged?.Invoke(isRunning);
        }
            
    }
}
