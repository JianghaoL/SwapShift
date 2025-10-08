using UnityEngine;

public class MovementHandler : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _runSpeed = 5f;
    [SerializeField] private float _sprintSpeed = 10f;
    [SerializeField] private float _gravity = -9.81f;

    [Header("Face Direction Settings")]
    [SerializeField] private Transform _cameraTransform;

    private CharacterController _characterController;
    private float _currentSpeed;
    private Vector3 _moveDirection;

    private void Start()
    {
        _characterController = GetComponent<CharacterController>();
        _currentSpeed = _runSpeed;
    }

    public void HandleMovement(Vector3 move) //Fundamental movement function
    {
        _characterController.Move(move * _currentSpeed * Time.deltaTime);
    }

    public void HandleSpeedChange(KeyCode key)//Sprint and walk speed setter
    {
        if (Input.GetKey(key))
        {
            _currentSpeed = _sprintSpeed;
        }
        else
        {
            _currentSpeed = _runSpeed;
        }
    }

    public void HandleStop(Vector3 direction)//Stop character if no input
    {
        if (direction.magnitude < 0.1f)
        {
            _moveDirection = Vector3.zero;
        }
    }

    public void HandlePlayerDirection(Vector3 direction)//Rotate player character to face movement direction
    {
        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + _cameraTransform.eulerAngles.y;
            Quaternion rotation = Quaternion.Euler(0f, targetAngle, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 10f);
            _moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
        }
    }

    public void HandleEnemyDirection(Vector3 direction)//Rotate enemy characters to face movement direction
    {
        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0f, targetAngle, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 10f);
            _moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
        }
    }

    public void HandleSlowDownTime(KeyCode key, float slowDown)
    {
        if (Input.GetKey(key))
        {
            Time.timeScale = slowDown;
        }

        if (Input.GetKeyUp(key))
        {
            Time.timeScale = 1f;
        }
    }

    public Vector3 GetMoveDirection()//Return current move direction
    {
        return _moveDirection;
    }

    public void HandleGravity()
    {
        if (!_characterController.isGrounded)
        {
            _characterController.Move(new Vector3(0f, _gravity * Time.deltaTime, 0f));
        }
    }
}
