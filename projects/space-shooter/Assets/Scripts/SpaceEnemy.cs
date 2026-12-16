using UnityEngine;

public class SpaceEnemy : MonoBehaviour
{
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private int health = 1;
    [SerializeField] private int scoreValue = 10;

    private void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);
        if (transform.position.y < -7f) Destroy(gameObject);
    }

    public void TakeDamage(int amount)
    {
        health -= Mathf.Max(1, amount);
        if (health <= 0)
        {
            SpaceGameManager.Instance?.AddScore(scoreValue);
            Destroy(gameObject);
        }
    }
}
