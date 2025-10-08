using TMPro;
using UnityEngine;

public class EnemyNumberIndicator : MonoBehaviour
{
    [SerializeField] private TextMeshPro _armor;
    [SerializeField] private TextMeshPro _attack;

    [SerializeField] private string _armorPrefix = "Armor: ";
    [SerializeField] private string _attackPrefix = "Attack: ";

    private Health _health;
    private AttackBehavior _attackBehavior;

    private void Start()
    {
        _health = GetComponent<Health>();
        _attackBehavior = GetComponent<AttackBehavior>();
    }

    private void Update()
    {
        _armor.text = _armorPrefix + _health.GetArmor().ToString();
        _attack.text = _attackPrefix + _attackBehavior.GetAttack().ToString();
    }
}
