using System.Collections;
using UnityEngine;

public class CheckPointManager : MonoBehaviour
{
    public static CheckPointManager Instance;

    [Header("Check Point Record")]
    [SerializeField] private float _checkPointTimer = 1f;

    private Transform _playerTransform;
    private float _tempTimer = 0f;
    private Vector3 _lastCheckPoint = Vector3.zero;

    [Header("Respawn")]

    [SerializeField] GameObject _deathUI;
    [SerializeField] float _respawnTimer = 1f;

    private bool _dead = false;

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

    private void Update()
    {
        RecordCheckPoint();
    }

    private void RecordCheckPoint()
    {
        if (_dead) return;

        if (_tempTimer >= _checkPointTimer)
        {
            _lastCheckPoint = _playerTransform.position;
            _tempTimer = 0f;
            return;
        }

        _tempTimer += Time.deltaTime;
    }

    private void MovePlayer(GameObject player)
    {
        player.transform.position = _lastCheckPoint;
    }

    public IEnumerator RespawnPlayer(GameObject player)
    {
        _dead = true;
        Time.timeScale = 0f;
        _deathUI.SetActive(_dead);

        yield return new WaitForSecondsRealtime(_respawnTimer);

        MovePlayer(player);
        player.GetComponent<Health>().SetHealth(player.GetComponent<Health>().GetMaxHealth());

        _dead = false;
        Time.timeScale = 1f;
        _deathUI.SetActive(_dead);
    }

    public void Reset()
    {
        _deathUI.SetActive(false);
        _dead = false;
        _tempTimer = 0f;
        _lastCheckPoint = Vector3.zero;
        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }
}
