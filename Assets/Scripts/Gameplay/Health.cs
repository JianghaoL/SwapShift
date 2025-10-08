using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float _maxHealth = 100f;
    [SerializeField] private float _armor = 0f;
    [SerializeField] private GameObject _armorPrefab;

    private float _currentHealth;
    private IndividualProperty _property;

    [Header("Debug")]
    [SerializeField] private bool _isInvincible = false;
    [SerializeField] Material enemyMaterial;
    [SerializeField] Material enemyHitMaterial;

    private Material _originalMaterial;

    private void Start()
    {
        _currentHealth = _maxHealth;

        if (gameObject.CompareTag("Enemy")) // Change material for enemies
        {
            _property = GetComponent<IndividualProperty>();
            _armor = _property.GetArmor();

            if (_armor != 0f)
            {
                GameObject _armorVisual = Instantiate(_armorPrefab, Vector3.zero, Quaternion.identity);
                _armorVisual.transform.SetParent(transform, false);
            }

            Renderer renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                _originalMaterial = enemyMaterial;
                renderer.material = _originalMaterial;
            }
        }
    }

    private void Update()
    {
        if (_property != null)
        {
            _armor = _property.GetArmor();
        }

        CheckDie();
    }

    private void CheckDie()
    {
        if (_currentHealth <= 0 && !_isInvincible)
        {
            Die();
        }
    }

    private void OnEnemyHit() //Visual feedback on enemy hit
    {
        if (gameObject.CompareTag("Enemy"))
        {
            Renderer renderer = GetComponent<Renderer>();
            if (renderer != null && enemyHitMaterial != null)
            {
                renderer.material = enemyHitMaterial;
                Invoke("ResetMaterial", 0.2f); // Reset material after 0.2 seconds
            }
        }
    }

    private void ResetMaterial() //Reset enemy material after hit
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null && _originalMaterial != null)
        {
            renderer.material = _originalMaterial;
        }
    }



    // Public Methods

    public void TakeDamage(float damage)//Damage handler
    {
        float _deltaHealth = 0;

        _deltaHealth = damage - damage * (_armor / _maxHealth);

        if (_isInvincible) // for debug purposes
        {
            Debug.Log("Character is invincible. No damage taken.");
            return;
        }
        OnEnemyHit();
        _currentHealth -= _deltaHealth;
    }

    public void Kill()//Instant death handler
    {
        _currentHealth = 0;
        Debug.Log("Character killed.");
    }

    public void Die()//Death handler
    {
        if (gameObject.CompareTag("Player"))
        {
            StartCoroutine(CheckPointManager.Instance.RespawnPlayer(gameObject));
        }
        else // Destroy non-player character
        {
            Destroy(gameObject);
            GameStateManager.EnemyDefeated();
            EnemyManager.Instance.RemoveEnemyFromList(gameObject);
        }
    }

    public void SetHealth(float health)
    {
        _currentHealth = health;
    }

    public float GetMaxHealth()
    {
        return _maxHealth;
    }

    public float GetCurrentHealth()//Returns current health
    {
        return _currentHealth;
    }

    public float GetArmor()
    {
        return _armor;
    }

    public void SetInvincible(bool invincible)
    {
        _isInvincible = invincible;
    }
}
