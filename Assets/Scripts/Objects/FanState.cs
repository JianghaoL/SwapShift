using UnityEngine;

public class FanState : MonoBehaviour
{

    [SerializeField] private float _rotateSpeed = 1.0f;
    [SerializeField] private GameObject _collider;

    private bool _isActive;
    private IndividualState _individualState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _individualState = GetComponent<IndividualState>();
    }

    // Update is called once per frame
    void Update()
    {
        _isActive = _individualState.IsActive();

        _collider.SetActive(_isActive);

        if ( _isActive)
        {
            transform.Rotate(Vector3.up, _rotateSpeed * Time.deltaTime);
        }
    }
}
