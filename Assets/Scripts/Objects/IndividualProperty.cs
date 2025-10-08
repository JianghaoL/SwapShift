using UnityEngine;

public class IndividualProperty : MonoBehaviour
{
    [SerializeField] private bool _inBattleChangeable = false;

    [Header("If Can Change with Enemy")]
    [SerializeField] private float _armor;
    [SerializeField] private float _damage;

    private float[] _allProperties;

    [Header("If CanNOT Change with Enemy")]
    [SerializeField] private bool _propertyFlag;

    private void Awake()
    {
        if (_inBattleChangeable)
        {
            _allProperties = new float[2];
            _allProperties[0] = _armor;
            _allProperties[1] = _damage;
        }
        else
        {

        } 
    }

    public float[] GetAllProperties()
    {
        return _allProperties;
    }

    public void SetAllProperties(float[] allProperties)
    {
        Debug.Log($"{gameObject.name} has following properties {allProperties[0]} , {allProperties[1]}");
        for (int i = 0; i < _allProperties.Length; i++)
        {
            _allProperties[i] = allProperties[i];
        }

        _armor = _allProperties[0];
        _damage = _allProperties[1];
    }

    public void SetAllProperties(float armor, float damage)
    {
        Debug.Log($"{gameObject.name} has following properties {armor} , {damage}");
        _armor = armor;
        _damage = damage;
    }

    public bool GetPropertyFlag() 
    { 
        return _propertyFlag;
    }

    public void SetPropertyFlag(bool flag)
    {
        _propertyFlag = flag;
    }

    public float GetArmor()
    {
        return _armor;
    }

    public float GetDamage()
    {
        return _damage;
    }
}
