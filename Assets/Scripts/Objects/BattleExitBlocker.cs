using System.Collections;
using UnityEngine;

public class BattleExitBlocker : MonoBehaviour
{
    [SerializeField] private string _promptText = "There are enemies near you!\nDefeat all of them to proceed.";
    [SerializeField] private float _showTime;

    private void Start()
    {
        GetComponent<Collider>().enabled = true;
    }

    private void Update()
    {
        GetComponent<Collider>().enabled = GameStateManager.IsInBattle();
    }

    private void OnCollisionEnter(Collision collision)
    {
        StartCoroutine(UIManager.Instance.ShowPromptText(_promptText, _showTime));
    }
}
