using System.Linq;
using UnityEngine;

public class AttackBehavior : MonoBehaviour
{
    [SerializeField] private bool _isCloseAttack;

    [Header("Close Attack")]
    [SerializeField] private GameObject _swordPrefab;
    [SerializeField] private Transform _swordSpawnPoint;
    [SerializeField] private KeyCode _closeAttackKey = KeyCode.Mouse0;
    [SerializeField] private float _closeAttackRange = 2f;
    [SerializeField] private float _closeAttackDamage;
    [SerializeField] private float _closeAttackCooldown = 1f;
    [SerializeField] private LayerMask _closeAttackLayerMask;

    private float _closeAttackTimer;
    private int _mask;
    private bool _isActiveAttacking;
    private Transform _player;
    private IndividualState _individualState;
    private IndividualProperty _individualProperty;

    private void Start()
    {
        _closeAttackTimer = _closeAttackCooldown; // Initialize timer to allow immediate attack
        
        if (gameObject.CompareTag("Enemy"))
        {
            _mask = LayerMask.GetMask("Player");
            _individualState = GetComponent<IndividualState>();
            _individualProperty = GetComponent<IndividualProperty>();
        }
        else
        {
            _mask = LayerMask.GetMask("Enemy");
        }

        _player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        if (_individualProperty != null)
        {
            _closeAttackDamage = _individualProperty.GetDamage();
        }

        if (_individualState != null)
        {
            Debug.Log(_individualState.IsActive());
            if (_isActiveAttacking && _individualState.IsActive())
            {
                CloseAttackTimer();
                return;
            }
        }

        if (gameObject.CompareTag("Player"))
        {
            CloseAttackTimer();
            return;
        }

        if (Vector3.Distance(gameObject.transform.position, _player.position) <= _closeAttackRange)
        {
            _isActiveAttacking = true;
        }
    }

    private void CloseAttackTimer()
    {
        if (!_isCloseAttack) return;

        if (_closeAttackTimer >= _closeAttackCooldown)
        {
            if (Input.GetKeyDown(_closeAttackKey) && gameObject.CompareTag("Player")) // Player input attack
            {
                PerformCloseAttack();
                _closeAttackTimer = 0f;
            }
            else if (gameObject.CompareTag("Enemy")) // Enemy auto-attack
            {
                
                PerformCloseAttack();
                _closeAttackTimer = 0f;
               
            }
        }
        else
        {
            _closeAttackTimer += Time.deltaTime;
        }
    }

    private void PerformCloseAttack()//Fundamental melee attack function
    {
        // Instantiate sword prefab at spawn point
        if (_swordPrefab != null && _swordSpawnPoint != null)
        {
            GameObject sword = Instantiate(_swordPrefab, _swordSpawnPoint.position, _swordSpawnPoint.rotation);
            sword.transform.SetParent(_swordSpawnPoint); // Parent to spawn point for correct positioning
            Destroy(sword, 0.7f); // Destroy sword after 1 second
        }
        Vector3 center = _swordSpawnPoint.position;

        Collider[] hits = Physics.OverlapSphere(
            center,
            _closeAttackRange,
            _mask,
            QueryTriggerInteraction.Ignore
        );

        var uniqueTargets = hits
            .Where(c => c.transform.root != transform.root)
            .GroupBy(c => c.transform.root) // group colliders that belong to the same character
            .Select(g => g.First())
            .ToArray();

        foreach (var c in uniqueTargets)
        {
            Transform root = c.transform.root;
            var health = root.GetComponent<Health>();
            health?.TakeDamage(_closeAttackDamage);
        }
    }

    public bool IsActiveAttacking()
    {
        return _isActiveAttacking;
    }

    public void SetActiveAttacking(bool active)
    {
        _isActiveAttacking = active;
    }

    public float GetAttack()
    {
        return _closeAttackDamage;
    }
}
