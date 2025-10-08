using DG.Tweening;
using UnityEngine;

public class SpikeBehavior : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 1f;
    [SerializeField] private float _movePosition = 1f;
    private IndividualState _state;
    private bool _isMoving = false;

    private void Start()
    {
        _state = GetComponent<IndividualState>();
    }

    private void Update()
    {
        OnStateChange();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            collision.collider.GetComponent<Health>().Kill();
        }
    }

    private void OnStateChange()
    {
        if (!_state.IsActive() && !_isMoving)
        {
            GetComponent<Collider>().isTrigger = true;
            transform.DOMoveY(-_movePosition, _moveSpeed).OnComplete(() => { _isMoving = false; });
            _isMoving = true;
        }

        if (_state.IsActive() && !_isMoving)
        {
            GetComponent<Collider>().isTrigger = false;
            transform.DOMoveY(0.5f, _moveSpeed).OnComplete(() => { _isMoving = false; });
            _isMoving = true;
        }
    }
}
