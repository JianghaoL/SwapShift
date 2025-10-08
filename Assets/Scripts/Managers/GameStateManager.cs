using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    [Header("Game State Settings")]

    [SerializeField] private bool _isInBattle = true;
    private int _enemiesDefeated = 0;
    private int _enemiesToDefeat; // Number of enemies to defeat to level up
    private int _currentLevel = 1;

    [Header("Gameplay Settings")]
    [SerializeField] private float _inBattleRaycastDistance = 10f;
    [SerializeField] private float _outBattleRaycastDistance = 35f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(Instance);
        }

        Reset();
    }

    private void Update()
    {
        if (_isInBattle) SpecialSkillHandler.Instance.SetRaycastDistance(_inBattleRaycastDistance);
        else SpecialSkillHandler.Instance.SetRaycastDistance(_outBattleRaycastDistance);
    }

    public static bool IsInBattle()
    {
        return Instance._isInBattle;
    }

    public static void SetInBattle(bool inBattle)
    {
        Instance._isInBattle = inBattle;
    }

    public static void EnemyDefeated()
    {
        Instance._enemiesDefeated++;
        if (Instance._enemiesDefeated >= Instance._enemiesToDefeat)
        {
            Instance._isInBattle = false;

            Debug.Log("All enemies defeated! Level Up!");
        }
    }

    public void Reset()
    {
        SetInBattle(false);
        _enemiesDefeated = 0;
        _enemiesToDefeat = GameObject.FindGameObjectsWithTag("Enemy").Length;
    }
}
