using UnityEngine;

public class IndividualState : MonoBehaviour
{
    [SerializeField] private bool _isActive;

    public bool IsActive()
    {
        return _isActive;
    }

    public void SetActive(bool isActive)
    {
        _isActive = isActive;
    }
}
