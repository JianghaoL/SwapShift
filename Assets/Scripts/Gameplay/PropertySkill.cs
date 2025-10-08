using UnityEngine;

public class PropertySkill : MonoBehaviour
{
    private bool _isSkillActive;
    private bool _isInBattle;
    private float _timer;

    [Header("In Battle Setting")]
    [SerializeField] private float _skillCooldown;
    [SerializeField] private KeyCode _inBattleSkillKey = KeyCode.Alpha3;
    [SerializeField] private KeyCode _inBattleChangePropertyKey = KeyCode.F;
    [SerializeField] private LayerMask _inBattleLayerMask;
    [SerializeField] private LayerMask _cullingMask;
    [SerializeField] private Material _defaultMaterial;
    [SerializeField] private Material _highlightMaterial;
    [SerializeField] private GameObject _indicator;
    [SerializeField] private float _hoverHeight;

    //[SerializeField] private 

    private GameObject _selectedObject;
    private GameObject _previousTarget;
    private GameObject _currentTarget;
    private GameObject[] _allItems;
    private GameObject[] _tempTargets;
    private int _currentIndex;

    [Header("Out of Battle Setting")]
    [SerializeField] private KeyCode _outOfBattleSkillKey = KeyCode.Alpha3;
    [SerializeField] private KeyCode _exitInteractionKey = KeyCode.Q;
    [SerializeField] private LayerMask _outOfBattleLayerMask;

    private GameObject _switchPropertyTarget;

    private void Start()
    {
        _indicator.SetActive(false);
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
        //switch states of two objects
        if (!_isSkillActive)
        {
            Debug.Log("Out of Battle: Selecting Object");
            SelectObject(_outOfBattleSkillKey, _outOfBattleLayerMask);
            return;
        }
        Debug.Log("Out of Battle: Switching Property");

        SwitchState();
    }

    private void InBattleSkill()
    {
        _timer += Time.unscaledDeltaTime;
        if (_timer < _skillCooldown) return; // Skill is on cooldown

        if (!_isSkillActive) SelectObject(_inBattleSkillKey, _inBattleLayerMask);

        SwitchTarget();

        ChangeProperty();
    }

    private void SelectObject(KeyCode skillKey, LayerMask layerMask) // Select an enemy (layerMask = enemy)
    {
        _selectedObject = SpecialSkillHandler.Instance.SelectObject(skillKey, layerMask, "Property");
        if (_isInBattle && _isSkillActive) EnterInBattleSkill();
    }

    private void EnterInBattleSkill()
    {
        _indicator.SetActive(true);
        _allItems = GameObject.FindGameObjectsWithTag("Property Changeable");
        _currentIndex = 0;
        SpecialSkillHandler.Instance.ResetIndex(0);

        if (_allItems.Length > 0)
            _currentTarget = _allItems[_currentIndex];

        _currentTarget.GetComponent<Renderer>().material = _highlightMaterial; // Highlight object
        _previousTarget = _currentTarget;
        SpecialSkillHandler.Instance.MoveObjectToTarget(_currentTarget.transform, _indicator, _hoverHeight);

        Time.timeScale = 0f; // Pause time
        FindAnyObjectByType<ThirdPersonCameraControl>().BattleTransition(true, _cullingMask);
    }

    private void SwitchTarget()
    {
        {
            if (_selectedObject == null) return;
            _tempTargets = SpecialSkillHandler.Instance.SwitchTarget(_currentTarget, _previousTarget, _allItems, _defaultMaterial, _highlightMaterial);

            _previousTarget = _tempTargets[0];
            _currentTarget = _tempTargets[1];

            Debug.Log("Previous target = " + _previousTarget);
            Debug.Log("Current target = " + _currentTarget);

            SpecialSkillHandler.Instance.MoveObjectToTarget(_currentTarget.transform, _indicator, _hoverHeight);

            //_previousTarget = _currentTarget;
        }
    }

    private void ChangeProperty() // In battle
    {
        if (Input.GetKeyDown(_inBattleChangePropertyKey) && _selectedObject != null && _selectedObject != _currentTarget)
        {
            //Change property logic
            _currentTarget.GetComponent<Renderer>().material = _defaultMaterial;

            float _tempArmor = _selectedObject.GetComponent<IndividualProperty>().GetAllProperties()[0];
            float _tempDamage = _selectedObject.GetComponent<IndividualProperty>().GetAllProperties()[1];


            _selectedObject.GetComponent<IndividualProperty>().SetAllProperties(_currentTarget.GetComponent<IndividualProperty>().GetAllProperties()); // Change state of two selected objects
            _currentTarget.GetComponent<IndividualProperty>().SetAllProperties(_tempArmor, _tempDamage);
                
            _indicator.SetActive(false);
            _selectedObject = null;
            _currentTarget = null;
            _isSkillActive = false;
            
            Time.timeScale = 1f; // Resume normal time
            _timer = 0f; // Reset timer for cooldown
            FindAnyObjectByType<ThirdPersonCameraControl>().BattleTransition(false, _cullingMask);
        }
    }

    private void SwitchState() // out of battle
    {
        if (Input.GetKeyDown(_exitInteractionKey))
        {
            _selectedObject = null;
            _currentTarget = null;
            _isSkillActive = false;
            return;
        }

        _switchPropertyTarget = SpecialSkillHandler.Instance.SelectObject(_outOfBattleSkillKey, _outOfBattleLayerMask, "Property");

        if (_switchPropertyTarget == _selectedObject)
        {
            _selectedObject = null;
            _currentTarget = null;
            _isSkillActive = false;
            return;
        }

        _selectedObject.GetComponent<IndividualProperty>().SetPropertyFlag(_switchPropertyTarget.GetComponent<IndividualProperty>().GetPropertyFlag());
        _switchPropertyTarget.GetComponent<IndividualProperty>().SetPropertyFlag(!_selectedObject.GetComponent<IndividualProperty>().GetPropertyFlag());

        _selectedObject = null;
        _currentTarget = null;
        _isSkillActive = false;
    }


    // Public Methods

    public void SetInBattle(bool inBattle) => _isInBattle = inBattle;

    public void SetSkillActive(bool active) => _isSkillActive = active;
}

