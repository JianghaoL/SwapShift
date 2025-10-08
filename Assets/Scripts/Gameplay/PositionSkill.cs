using System;
using System.Threading;
using Unity.Cinemachine;
using UnityEngine;

public class PositionSkill : MonoBehaviour
{
    private bool _isSkillActive;
    private bool _isInBattle;
    private float _timer;

    [Header("In Battle Settings")]
    [SerializeField] private float _skillCooldown = 5f;
    [SerializeField] private KeyCode _inBattleSkillKey = KeyCode.Alpha1;
    [SerializeField] private KeyCode _inBattleDropKey = KeyCode.F;
    [SerializeField] private LayerMask _inBattleLayerMask;
    [SerializeField] private LayerMask _cullingMask;
    [SerializeField] private float _hoverHeight = 2f;
    [SerializeField] private Material _highlightMaterial;
    [SerializeField] private Material _defaultMaterial;
    [SerializeField] private GameObject _camera;

    private GameObject _selectedObject;
    private GameObject _switchPositionObject;
    private GameObject _currentTarget;
    private GameObject _previousTarget;
    private GameObject[] _allEnemies;
    private GameObject[] tempTargets;
    private int _currentIndex;

    [Header("Out of Battle Settings")]
    [SerializeField] private KeyCode _outOfBattleSkillKey = KeyCode.Alpha1;
    [SerializeField] private KeyCode _exitInteractionKey = KeyCode.Q;
    [SerializeField] private LayerMask _outOfBattleLayerMask;

    private void Start()
    {
        _timer = _skillCooldown; // Initialize timer to allow immediate skill use
        _isInBattle = GameStateManager.IsInBattle();
        _isSkillActive = false;
    }

    private void Update()
    {
        SetInBattle(GameStateManager.IsInBattle());
        
        if (_isInBattle)
        {
            InBattleSkill();
        }
        else
        {
            OutOfBattleSkill();
        }
    }

    private void OutOfBattleSkill()
    {
        if (!_isSkillActive)
        {
            Debug.Log("Out of Battle: Selecting Object");
            SelectObject(_outOfBattleSkillKey, _outOfBattleLayerMask);
            return;
        }
        Debug.Log("Out of Battle: Switching Position");
        SwitchPosition();
    }

    private void InBattleSkill()
    {
        _timer += Time.unscaledDeltaTime;
        if (_timer < _skillCooldown) return; // Skill is on cooldown

        if (!_isSkillActive) SelectObject(_inBattleSkillKey, _inBattleLayerMask);

        SwitchTarget();
        DropObject();
    }

    private void SelectObject(KeyCode skillKey, LayerMask layerMask) // Select rock and find enemies
    {
        _selectedObject = SpecialSkillHandler.Instance.SelectObject(skillKey, layerMask, "Position");

        if (_isInBattle && _isSkillActive) EnterInBattleSkill();
    } 

    private void EnterInBattleSkill()
    {
        _allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        _currentIndex = 0;
        SpecialSkillHandler.Instance.ResetIndex(0);

        if (_allEnemies.Length > 0)
            _currentTarget = _allEnemies[_currentIndex];

        _currentTarget.GetComponent<Renderer>().material = _highlightMaterial; // Highlight enemy
        _previousTarget = _currentTarget;
        SpecialSkillHandler.Instance.MoveObjectToTarget(_currentTarget.transform, _selectedObject, _hoverHeight);

        Time.timeScale = 0f; // Pause time
        FindAnyObjectByType<ThirdPersonCameraControl>().BattleTransition(true, _cullingMask);
    }

    private void SwitchTarget() // Switch between enemies
    {
        if (_selectedObject == null) return;
        tempTargets = SpecialSkillHandler.Instance.SwitchTarget(_currentTarget, _previousTarget, _allEnemies, _defaultMaterial, _highlightMaterial);

        _previousTarget = tempTargets[0];
        _currentTarget = tempTargets[1];

        Debug.Log("Previous target = " + _previousTarget);
        Debug.Log("Current target = " + _currentTarget);

        SpecialSkillHandler.Instance.MoveObjectToTarget(_currentTarget.transform, _selectedObject, _hoverHeight);

        //_previousTarget = _currentTarget;
    }

    private void DropObject()
    {
        if (Input.GetKeyDown(_inBattleDropKey) && _selectedObject != null)
        {
            _selectedObject.GetComponent<Rigidbody>().isKinematic = false; // Make rock non-kinematic
            _currentTarget.GetComponent<Health>()?.Kill(); // Kill the enemy

            _selectedObject = null;
            _currentTarget = null;
            _isSkillActive = false;
            Time.timeScale = 1f; // Resume normal time
            _timer = 0f; // Reset timer for cooldown
            FindAnyObjectByType<ThirdPersonCameraControl>().BattleTransition(false, _cullingMask);
        }
    }

    private void SwitchPosition() // out of battle position switch
    {
        if (Input.GetKeyDown(_exitInteractionKey))
        {
            _switchPositionObject = null;
            _selectedObject = null;
            _isSkillActive = false;
            return;
        }

        Vector3 temp = _selectedObject.transform.position;
        _switchPositionObject = SpecialSkillHandler.Instance.SelectObject(_outOfBattleSkillKey, _outOfBattleLayerMask, "Position");
        
        _selectedObject.transform.position = _switchPositionObject.transform.position;
        _switchPositionObject.transform.position = temp;
        
        temp = Vector3.zero;
        _switchPositionObject = null;
        _selectedObject = null;
        _isSkillActive = false;   
    }

    // Public Methods
    public void SetInBattle(bool inBattle) => _isInBattle = inBattle;

    public void SetSkillActive(bool active) => _isSkillActive = active;
}
