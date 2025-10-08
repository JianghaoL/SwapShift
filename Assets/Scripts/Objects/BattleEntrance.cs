using UnityEngine;

public class BattleEntrance : MonoBehaviour
{
    [SerializeField] private bool _setGameInBattle = true;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            GameStateManager.SetInBattle(_setGameInBattle);
        }
    }
}
