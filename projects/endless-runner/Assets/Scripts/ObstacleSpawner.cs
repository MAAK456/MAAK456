using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private float minInterval = 1.1f;
    [SerializeField] private float maxInterval = 2.2f;
    [SerializeField] private Vector2 spawnPosition = new Vector2(12f, -2.5f);

    private float countdown;

    private void Start() => ScheduleNext();

    private void Update()
    {
        if (RunnerGameManager.Instance != null && RunnerGameManager.Instance.IsGameOver) return;
        countdown -= Time.deltaTime;
        if (countdown > 0f || obstaclePrefab == null) return;

        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
        ScheduleNext();
    }

    private void ScheduleNext() => countdown = Random.Range(minInterval, maxInterval);
}
