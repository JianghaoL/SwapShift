using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] GameObject[] _tutorials;

    private bool _isPuzzleFinished;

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

        SceneManager.sceneLoaded += OnSceneLoaded;

        SetPuzzleFinished(false);
        ShowTutorial(SceneManager.GetActiveScene().buildIndex - 1);
    }

    private void Update()
    {
        HandleExit();
        HandleRestart();
        HandleCheat();
        CloseTutorial();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetPuzzleFinished(false);
        EnemyManager.Instance.Reset();
        UIManager.Instance.Reset();
        GameStateManager.Instance.Reset();
        CheckPointManager.Instance.Reset();
        ShowTutorial(SceneManager.GetActiveScene().buildIndex - 1);
    }

    private void HandleExit()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    private void HandleRestart()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void HandleCheat()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            GameObject.FindGameObjectWithTag("Player").GetComponent<Health>().SetInvincible(true);
        }
        else if (Input.GetKeyDown(KeyCode.F2))
        {
            GameObject.FindGameObjectWithTag("Player").GetComponent<Health>().SetInvincible(true);
        }
    }

    private void CloseTutorial()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            foreach (GameObject tutorial in _tutorials)
            {
                tutorial.SetActive(false);
            }
        }
    }

    public bool IsPuzzleFinished()
    {
        return _isPuzzleFinished;
    }

    public void SetPuzzleFinished(bool isPuzzleFinished)
    {
        _isPuzzleFinished = isPuzzleFinished;
    }

    public void ShowTutorial(int index)
    {
        foreach (GameObject tutorial in _tutorials)
        {
            tutorial.SetActive(false);
        }

        _tutorials[index].SetActive(true);
    }
}
