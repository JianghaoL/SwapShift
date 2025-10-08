using UnityEngine;

public class EnemyMovementAI : MonoBehaviour
{
    [SerializeField] private float _detectionRange = 20f;
    [SerializeField] private float _stoppingDistance = 2f;

    private Transform _playerTransform;
    private float _distanceToPlayer;
    private MovementHandler _movementHandler;
    private IndividualState _individualState;

    private void Awake()
    {
        _individualState = GetComponent<IndividualState>();
        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        _movementHandler = GetComponent<MovementHandler>();
    }

    private void Update()
    {
        if (!_individualState.IsActive()) return;

        _distanceToPlayer = UpdateDistance(_playerTransform);
        HandleMovementBehavior(_distanceToPlayer);
    }

    private float UpdateDistance(Transform playerTransform)//Calculate distance to player
    {
        return Vector3.Distance(transform.position, playerTransform.position);
    }

    private void HandleMovementBehavior(float distanceToPlayer)//Decide movement behavior based on distance to player
    {
        if (distanceToPlayer <= _detectionRange && distanceToPlayer > _stoppingDistance)
        {
            Vector3 directionToPlayer = (_playerTransform.position - transform.position).normalized;
            _movementHandler.HandleEnemyDirection(directionToPlayer);
            _movementHandler.HandleMovement(_movementHandler.GetMoveDirection());
            
        }
        else if (distanceToPlayer <= _stoppingDistance)
        {
            _movementHandler.HandleMovement(Vector3.zero);
        }

        _movementHandler.HandleGravity();
    }
}
