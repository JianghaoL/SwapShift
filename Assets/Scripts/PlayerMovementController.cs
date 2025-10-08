using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _gravity = -9.81f;
    [SerializeField] private float _runSpeed = 5f;
    [SerializeField] private float _sprintSpeed = 10f;
    [SerializeField] private float _walkSpeed = 2f;
    [SerializeField] private float _jumpHeight = 2f;
    [SerializeField] private bool _isGrounded;

    [Header("Face Direction Settings")]
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private bool _faceCameraDirection = true;

    //private CharacterController _characterController;
    private PlayerInputControl _playerInputControl;
    private Rigidbody _rigidbody;
    private InputAction _move, _sprint, _walk, _jump;

    private float _currentSpeed;
    private Vector3 _playerInput;

    private void Start()
    {
        _currentSpeed = _runSpeed;

        _playerInputControl = new PlayerInputControl();
        _rigidbody = GetComponent<Rigidbody>();

        _move = _playerInputControl.Move.Move;
        _sprint = _playerInputControl.Move.Sprint;
        _walk = _playerInputControl.Move.Walk;
        _jump = _playerInputControl.Move.Jump;

        _playerInputControl.Move.Enable();

        _move.performed += ctx => HandleRun();
        _sprint.performed += ctx => HandleSprint();
        _sprint.canceled += ctx => HandleSprintCancel();
        _walk.performed += ctx => HandleWalk();
        _walk.canceled += ctx => HandleWalkCancel();
        _jump.performed += ctx => HandleJump();
    }

    private void Update()
    {
        HandleGravity();
        _isGrounded = isGrounded();

        _playerInput = GetInput();
        HandleStop(_playerInput);

        HandleDirection();
    }

    private Vector3 GetInput()
    {
        Vector2 input = _move.ReadValue<Vector2>();
        return input;
    }

    private void HandleRun()
    {
        Vector2 input = _move.ReadValue<Vector2>();
        Debug.Log(input);
        Vector3 move = Vector3.Project(new Vector3(input.x, 0, input.y).normalized, transform.forward);
        Debug.Log("Move Input: " + move);
        _rigidbody.linearVelocity = move * _currentSpeed;
    }

    private void HandleStop(Vector3 input)
    {
        if (input == Vector3.zero && _isGrounded)
            _rigidbody.linearVelocity = new Vector3(0, _rigidbody.linearVelocity.y, 0);
    }

    private void HandleSprint()
    {
        _currentSpeed = _sprintSpeed;  
    }
    private void HandleSprintCancel()
    {
        _currentSpeed = _runSpeed;
    }

    private void HandleWalk()
    {   
        _currentSpeed = _walkSpeed;   
    }

    private void HandleWalkCancel()
    {
        _currentSpeed = _runSpeed;
    }

    private void HandleJump()
    {
        if (_isGrounded && _jump.ReadValue<float>() > 0)
        {
            float jumpVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
            Vector3 jump = new Vector3(0, jumpVelocity, 0);
            _rigidbody.linearVelocity = jump;
        }
    }

    private void HandleGravity()
    {
        if (!_isGrounded)
        {
            Vector3 gravityMove = new Vector3(0, _gravity * Time.deltaTime, 0);
            _rigidbody.linearVelocity += gravityMove;
        }
    }

    private bool isGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }

    private void HandleDirection()
    {
        if (_playerInput != Vector3.zero && _faceCameraDirection)
        {
            Vector3 forward = _cameraTransform.forward;
            Vector3 right = _cameraTransform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();
            Vector3 desiredMoveDirection = forward * _playerInput.y + right * _playerInput.x;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(desiredMoveDirection), Time.deltaTime * 10f);
            _rigidbody.rotation = Quaternion.Slerp(_rigidbody.rotation, Quaternion.LookRotation(desiredMoveDirection), Time.deltaTime * 10f);
        }
    }
}
