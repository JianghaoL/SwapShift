using UnityEngine;

public class SpikeMovement : MonoBehaviour
{
    [SerializeField] private float _rotateSpeed;

    private IndividualState _state;

    private void Start()
    {
        _state = transform.parent.GetComponent<IndividualState>();
    }

    private void Update()
    {
        if (_state.IsActive())
        {
            transform.Rotate(Vector3.up * _rotateSpeed * Time.deltaTime);
        }
    }
}
