using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BreakerBall : MonoBehaviour
{
    [SerializeField] private float launchSpeed = 8f;
    [SerializeField] private Transform paddle;
    private Rigidbody2D body;
    private bool launched;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = 0f;
    }

    private void Update()
    {
        if (!launched && paddle != null)
            transform.position = paddle.position + Vector3.up * 0.55f;
    }

    public void Launch()
    {
        if (launched) return;
        launched = true;
        Vector2 direction = new Vector2(Random.Range(-0.45f, 0.45f), 1f).normalized;
        body.velocity = direction * launchSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Paddle"))
        {
            float offset = (transform.position.x - collision.transform.position.x) /
                           Mathf.Max(0.1f, collision.collider.bounds.extents.x);
            Vector2 direction = new Vector2(Mathf.Clamp(offset, -1f, 1f), 1f).normalized;
            body.velocity = direction * launchSpeed;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("DeathZone")) return;
        BreakerGameManager.Instance?.LoseLife();
        Destroy(gameObject);
    }
}
