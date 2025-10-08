using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelFinish : MonoBehaviour
{
    [SerializeField] private string _promptText = "You need a key to proceed!";
    [SerializeField] private float _showTime = 1.5f;
    [SerializeField] private ParticleSystem _particleSystem;

    private void Start()
    {
        _particleSystem.Play();
        GetComponent<Collider>().enabled = true;
        GetComponent<Collider>().isTrigger = false;
    }

    private void Update()
    {
        GetComponent<Collider>().isTrigger = GameManager.Instance.IsPuzzleFinished();

        if (GameManager.Instance.IsPuzzleFinished())
        {
            _particleSystem.Stop();
            return;
        }

        if (!GameManager.Instance.IsPuzzleFinished() && !_particleSystem.isPlaying)
        {
            _particleSystem.Play();
            return;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            StartCoroutine(UIManager.Instance.ShowPromptText(_promptText, _showTime));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Level Completed!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
