using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightState : MonoBehaviour
{
    private bool _isActive;
    private Light _light;
    private IndividualState _individualState;

    private void Awake()
    {
        _light = GetComponent<Light>();
        _individualState = GetComponent<IndividualState>();
    }

    private void Update()
    {
        _isActive = _individualState.IsActive();
        _light.enabled = _isActive;
    }
}
