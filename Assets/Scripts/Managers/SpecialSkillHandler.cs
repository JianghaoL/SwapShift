using UnityEngine;

public class SpecialSkillHandler : MonoBehaviour
{
    public static SpecialSkillHandler Instance;

    [SerializeField] private float _raycastDistance;

    private int _currentIndex;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(Instance);
        }

        _currentIndex = 0;
    }

    public GameObject SelectObject(KeyCode inputKey, LayerMask layerMask, string skillName)
    {
        GameObject _selectedObject;

        if (Input.GetKeyDown(inputKey)) // Player input skill
        {
            Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 1f));
            if (Physics.Raycast(ray, out RaycastHit hitInfo, _raycastDistance, layerMask))
            {
                if (hitInfo.collider != null)
                {
                    _selectedObject = hitInfo.collider.gameObject;
                    Instance.SetSkillActive(true, skillName);
                    return _selectedObject;
                }
            }
        }
        return null;
    }

    public void MoveObjectToTarget(Transform target, GameObject selectedObject, float hoverHeight)
    {
        if (selectedObject != null && target != null)
        {
            selectedObject.transform.position = target.position + Vector3.up * hoverHeight;
        }
    }

    public GameObject[] SwitchTarget(GameObject _currentTarget, GameObject _previousTarget, GameObject[] _allEnemies,  Material _defaultMaterial,
        Material _highlightMaterial, KeyCode _inBattleLeft = KeyCode.Q,  KeyCode _inBattleRight = KeyCode.E ) // Switch between enemies
    {
        GameObject[] returnList = new GameObject[2];
        returnList[0] = _previousTarget;
        returnList[1] = _currentTarget;
        if (_currentTarget != null)
        {
            _previousTarget = _currentTarget;
            if (Input.GetKeyDown(_inBattleLeft))
            {
                if (_currentIndex == -1) _currentIndex = _allEnemies.Length - 1;
                _currentIndex = (_currentIndex - 1 + _allEnemies.Length) % _allEnemies.Length;
                _currentTarget = _allEnemies[_currentIndex];
                Debug.Log("Switched to Enemy: " + _currentTarget.name);
            }
            else if (Input.GetKeyDown(_inBattleRight))
            {
                if (_currentIndex >= _allEnemies.Length - 1) _currentIndex = -1;
                _currentIndex = (_currentIndex + 1) % _allEnemies.Length;
                _currentTarget = _allEnemies[_currentIndex];
                Debug.Log("Switched to Enemy: " + _currentTarget.name);
            }

            _previousTarget.GetComponent<Renderer>().material = _defaultMaterial; // Remove highlight from previous
            _currentTarget.GetComponent<Renderer>().material = _highlightMaterial; // Highlight current

            returnList[0] = _previousTarget;
            returnList[1] = _currentTarget;
        }
        return returnList;
    }

    public void SetSkillActive(bool active, string stateName)
    {
        switch (stateName)
        {
            case "Position":
                FindAnyObjectByType<PositionSkill>().GetComponent<PositionSkill>().SetSkillActive(active);
                break;
            case "State":
                FindAnyObjectByType<StateSkill>().GetComponent<StateSkill>().SetSkillActive(active);
                break;
            case "Property":
                FindAnyObjectByType<PropertySkill>().GetComponent<PropertySkill>().SetSkillActive(active);
                break;
            default:
                break;
        }
    }

    public void ResetIndex(int num)
    {
        _currentIndex = num;
    }

    public void SetRaycastDistance(float distance)
    {
        _raycastDistance = distance;
    }
}
