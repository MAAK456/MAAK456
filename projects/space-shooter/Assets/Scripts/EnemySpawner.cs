using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private Vector2 horizontalBounds = new Vector2(-7f, 7f);
    [SerializeField] private float spawnY = 6f;

    private float timer;

    private void Update()
    {
        if (enemyPrefab == null) return;
        timer += Time.deltaTime;
        if (timer < spawnInterval) return;

        timer = 0f;
        float x = Random.Range(horizontalBounds.x, horizontalBounds.y);
        Instantiate(enemyPrefab, new Vector3(x, spawnY, 0f), Quaternion.identity);
    }
}
