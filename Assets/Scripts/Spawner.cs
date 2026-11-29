using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private GameObject bombPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float initialSpawnInterval = 1.1f;
    [SerializeField] private float minSpawnInterval = 0.45f;
    [SerializeField] private float initialFallSpeed = 4.2f;
    [SerializeField] private float maxFallSpeed = 8.5f;
    [SerializeField] [Range(0f, 1f)] private float bombChance = 0.22f;
    [SerializeField] private float spawnY = 5.6f;
    [SerializeField] private float edgePadding = 0.8f;

    private float _timer;
    private float _elapsedTime;
    private float _minX = -7.5f;
    private float _maxX = 7.5f;

    private void Start()
    {
        Camera cam = Camera.main;
        if (cam != null && cam.orthographic)
        {
            float halfWidth = cam.orthographicSize * cam.aspect;
            _minX = -halfWidth + edgePadding;
            _maxX = halfWidth - edgePadding;
            spawnY = cam.orthographicSize + 0.6f;
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        _elapsedTime += Time.deltaTime;
        _timer += Time.deltaTime;

        float difficulty = Mathf.Clamp01(_elapsedTime / 60f);
        float currentInterval = Mathf.Lerp(initialSpawnInterval, minSpawnInterval, difficulty);

        if (_timer >= currentInterval)
        {
            _timer = 0f;
            float currentSpeed = Mathf.Lerp(initialFallSpeed, maxFallSpeed, difficulty);
            SpawnItem(currentSpeed);
        }
    }

    private void SpawnItem(float speed)
    {
        bool spawnBomb = bombPrefab != null && Random.value < bombChance;
        GameObject prefab = spawnBomb ? bombPrefab : coinPrefab;
        if (prefab == null) return;

        float x = Random.Range(_minX, _maxX);
        GameObject spawned = Instantiate(prefab, new Vector3(x, spawnY, 0f), Quaternion.identity);

        FallingItem item = spawned.GetComponent<FallingItem>();
        if (item != null)
        {
            item.Initialize(spawnBomb ? FallingItem.ItemType.Bomb : FallingItem.ItemType.Coin, speed);
        }
    }
}
