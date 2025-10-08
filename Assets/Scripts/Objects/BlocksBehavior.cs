using TMPro;
using UnityEngine;

public class BlocksBehavior : MonoBehaviour
{
    [SerializeField] private Material _harmfulMaterial;
    [SerializeField] private Material _unharmfulMaterial;

    [SerializeField] private string _harmfulName;
    [SerializeField] private string _unharmfulName;

    [SerializeField] private TextMeshPro _text;

    private IndividualProperty _individualProperty;
    private bool _isHarmful;

    private void Start()
    {
        _individualProperty = GetComponent<IndividualProperty>();
    }

    private void Update()
    {
        _isHarmful = _individualProperty.GetPropertyFlag();
        UpdateIndicator(_isHarmful);
    }

    private void UpdateIndicator(bool isHarmful)
    {
        switch (isHarmful)
        {
            case true:
                GetComponent<Renderer>().material = _harmfulMaterial;
                _text.text = _harmfulName;
                break;
            case false:
                GetComponent<Renderer>().material = _unharmfulMaterial;
                _text.text = _unharmfulName;
                break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (_isHarmful)
            {
                other.GetComponent<Health>().Kill();
            }
        }
    }
}
