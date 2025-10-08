using System.Collections;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private GameObject _promptText;

    private void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(Instance);
        }

        Reset();
    }

    public IEnumerator ShowPromptText(string prompt, float showTime)
    {
        _promptText.GetComponent<TextMeshProUGUI>().text = prompt;
        _promptText.SetActive(true);
        yield return new WaitForSeconds(showTime);
        _promptText.SetActive(false);
        _promptText.GetComponent<TextMeshProUGUI>().text = string.Empty;
    }

    public void Reset()
    {
        _promptText.SetActive(false);
    }
}
