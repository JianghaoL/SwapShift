using TMPro;
using UnityEngine;

public class ObjectNumberIndicator : MonoBehaviour
{
    [SerializeField] private TextMeshPro _armor;
    [SerializeField] private TextMeshPro _attack;

    [SerializeField] private string _armorPrefix = "Armor: ";
    [SerializeField] private string _attackPrefix = "Attack: ";

    private IndividualProperty _property;

    private void Start()
    {
        _property = GetComponent<IndividualProperty>();
    }

    private void Update()
    {
        _armor.text = _armorPrefix + _property.GetArmor().ToString();
        _attack.text = _attackPrefix + _property.GetDamage().ToString();
    }
}
