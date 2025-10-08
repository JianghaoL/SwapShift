using Unity.Cinemachine;
using UnityEngine;

public class ThirdPersonCameraControl : MonoBehaviour
{
    [Header("Zoom Settings")]
    [SerializeField] private float _zoomSpeed = 2f;
    [SerializeField] private float _lerpSpeed = 5f;
    [SerializeField] private float _minZoom = 2f;
    [SerializeField] private float _maxZoom = 10f;

    [Header("Battle Transition Settings")]
    [SerializeField] private LayerMask _cullingMask;
    [SerializeField] private float _offsetFromCenter = 20f;
    [SerializeField] private float _sizeOfView = 12f;

    private GameObject _mainCamera;
    private PlayerInputControl _playerInputControl;
    private CinemachineCamera _cinemachineCamera;
    private CinemachineOrbitalFollow _cinemachineOrbitalFollow;
    private float _targetZoom;
    private float _currentZoom;
    private Vector2 _tempScrollChange;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _mainCamera = Camera.main.gameObject;

        _playerInputControl = new PlayerInputControl();
        _cinemachineCamera = GetComponent<CinemachineCamera>();
        _playerInputControl.Enable();

        _cinemachineCamera = GetComponent<CinemachineCamera>();
        _cinemachineOrbitalFollow = GetComponent<CinemachineOrbitalFollow>();

        _targetZoom = _currentZoom = _cinemachineOrbitalFollow.Radius;

        _playerInputControl.CameraZoom.MouseZoom.performed += ctx => _tempScrollChange = ctx.ReadValue<Vector2>();
    }

    private void Update()
    {
        HandleZoom();
    }

    private void HandleZoom()
    {
        if (_tempScrollChange.y != 0)
        {
            _targetZoom -= _tempScrollChange.y * _zoomSpeed * Time.deltaTime;
            _targetZoom = Mathf.Clamp(_targetZoom, _minZoom, _maxZoom);
            _tempScrollChange = Vector2.zero;
        }
        if (Mathf.Abs(_currentZoom - _targetZoom) > 0.01f)
        {
            _currentZoom = Mathf.Lerp(_currentZoom, _targetZoom, Time.deltaTime * _lerpSpeed);
            _cinemachineOrbitalFollow.Radius = _currentZoom;
        }
    }

    private Vector3 GetMeanVector(Vector3[] vectors)
    {
        Vector3 sum = Vector3.zero;
        foreach (var vec in vectors)
        {
            sum += vec;
        }
        return sum / vectors.Length;
    }

    public void BattleTransition(bool active, LayerMask cullingMask)
    {
        if (active)
        {
            _cinemachineCamera.enabled = false;

            Vector3[] corners = new Vector3[GameObject.FindGameObjectsWithTag("Enemy").Length + 1];
            int index = 0;
            foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
            {
                corners[index] = enemy.transform.position;
                index++;
            }

            corners[corners.Length - 1] = GameObject.FindGameObjectWithTag("Player").transform.position;

            _mainCamera.transform.position = GetMeanVector(corners) + Vector3.up * _offsetFromCenter / 4f - Vector3.forward * _offsetFromCenter;
            _mainCamera.transform.LookAt(GetMeanVector(corners));


            _mainCamera.GetComponent<Camera>().cullingMask = cullingMask;
            _mainCamera.GetComponent<Camera>().orthographic = true;
            _mainCamera.GetComponent<Camera>().orthographicSize = _sizeOfView;
        }
        else
        {
            _mainCamera.GetComponent<Camera>().cullingMask = -1; // Reset to default
            _mainCamera.GetComponent<Camera>().orthographic = false;
            _cinemachineCamera.enabled = true;
        }
    }
}
