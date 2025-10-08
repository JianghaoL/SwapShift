using UnityEngine;

public class KeyBehavior : MonoBehaviour
{
    [SerializeField] private Transform _spawnPosition;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            GameManager.Instance.SetPuzzleFinished(true);

            GameObject keyModel = Instantiate(gameObject, Vector3.zero, Quaternion.identity);
            keyModel.GetComponent<Collider>().enabled = false;
            keyModel.GetComponent<Rigidbody>().isKinematic = true;

            keyModel.transform.SetParent(_spawnPosition, false);

            Destroy(gameObject);
        }
    }
}
