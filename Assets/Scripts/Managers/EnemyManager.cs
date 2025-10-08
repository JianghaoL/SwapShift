using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;

    private bool _isOneEnemyAttacking = false;
    private List<GameObject> _allEnemies = new List<GameObject>();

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
    }

    private void Update()
    {
        SetOnlyOneEnemyAttacking();
    }

    public void RemoveEnemyFromList(GameObject enemy)
    {
        foreach (GameObject go in _allEnemies)
        {
            if (go == enemy) _allEnemies.Remove(go);
            return;
        }
    }

    public bool IsOneEnemyAttacking() 
    {
        return _isOneEnemyAttacking; 
    }

    public void SetOnlyOneEnemyAttacking()
    {
        List<GameObject> activeEnemies = new List<GameObject>();
        foreach (GameObject go in _allEnemies)
        {
            if (go != null && go.GetComponent<AttackBehavior>().IsActiveAttacking())
            {
                activeEnemies.Add(go);
                go.GetComponent<AttackBehavior>().SetActiveAttacking(false);
            }
        }

        if (activeEnemies.Count > 0)
        {
            activeEnemies[0].GetComponent<AttackBehavior>().SetActiveAttacking(true); // Ensure only one enemy is attacking player.
        }

        _isOneEnemyAttacking = true;
    }

    public void Reset()
    {
        foreach (GameObject go in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            _allEnemies.Add(go);
        }
    }
}
