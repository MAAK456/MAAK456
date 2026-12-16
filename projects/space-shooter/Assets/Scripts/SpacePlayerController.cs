using UnityEngine;

public class SpacePlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireCooldown = 0.25f;

    private float nextFireTime;
    private Rigidbody2D body;
    private Vector2 movement;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        if (body != null) body.gravityScale = 0f;
    }

    private void Update()
    {
        movement = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    private void FixedUpdate()
    {
        Vector2 nextPosition = body != null
            ? body.position + movement * moveSpeed * Time.fixedDeltaTime
            : (Vector2)transform.position + movement * moveSpeed * Time.fixedDeltaTime;

        if (body != null) body.MovePosition(nextPosition);
        else transform.position = nextPosition;
    }

    private void Shoot()
    {
        if (projectilePrefab == null || firePoint == null) return;
        Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
            SpaceGameManager.Instance?.PlayerHit();
    }
}
