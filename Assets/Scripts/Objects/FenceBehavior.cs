using TMPro;
using UnityEngine;

public class FenceBehavior : MonoBehaviour
{
    [SerializeField] private KeyCode _breakFenceKey = KeyCode.Mouse0;
    [SerializeField] private bool _shouldBreak = false;
    [SerializeField] private TextMeshPro _canBreakText;
    [SerializeField] private string _canBreakStr = "(can break)";
    [SerializeField] private string _cannotBreakStr = "(cannot break)";

    private bool _canBreak;
    private IndividualProperty _property;

    private void Start()
    {
        gameObject.SetActive(true);
        _property = GetComponent<IndividualProperty>();
        _canBreak = _property.GetPropertyFlag();
    }

    private void Update()
    {
        _canBreak = _property.GetPropertyFlag();
        Debug.Log(_canBreak);
        BreakFence();
        SetText(_canBreak);
    }

    private void BreakFence()
    {
        if (_canBreak && _shouldBreak)
        {
            if (Input.GetKeyDown(_breakFenceKey))
            {
                gameObject.SetActive(false);
            }
        }
    }

    private void SetText(bool canBreak)
    {
        switch (canBreak)
        {
            case true:
                _canBreakText.text = _canBreakStr; 
                break;
            case false:
                _canBreakText.text = _cannotBreakStr;
                break;
        }
    }
}
