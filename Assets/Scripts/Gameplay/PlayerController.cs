using UnityEngine;

[RequireComponent(typeof(MovementHandler))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private KeyCode _sprintKey = KeyCode.LeftShift;
    [SerializeField] private KeyCode _slowDownKey = KeyCode.LeftControl;
    [SerializeField] private float _slowDownScale;
    private MovementHandler _movementHandler;
    private Vector3 _inputDirection;

    private void Start()
    {
        _movementHandler = GetComponent<MovementHandler>();
    }

    private void Update()
    {
        _inputDirection = GetInputDirection();
        _movementHandler.HandleSpeedChange(_sprintKey);
        _movementHandler.HandlePlayerDirection(_inputDirection);
        _movementHandler.HandleMovement(_movementHandler.GetMoveDirection());
        _movementHandler.HandleStop(_inputDirection);
        _movementHandler.HandleSlowDownTime(_slowDownKey, _slowDownScale);
        _movementHandler.HandleGravity();
    }

    private Vector3 GetInputDirection()//Update input directions
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        return new Vector3(horizontal, 0f, vertical).normalized;
    } 
}
