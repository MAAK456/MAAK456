using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
public class CatEscapeController : MonoBehaviour
{
    public float moveSpeed = 6f, jumpForce = 12f;
    public Transform groundCheck, spawnPoint;
    public float groundRadius = .18f;
    public LayerMask groundLayer, hazardLayer;
    public UnityEvent onCaught;
    private Rigidbody2D body;
    private bool locked;

    private void Awake() { body = GetComponent<Rigidbody2D>(); body.freezeRotation = true; }

    private void Update()
    {
        if (locked) return;
        float x = Input.GetAxisRaw("Horizontal");
        body.velocity = new Vector2(x * moveSpeed, body.velocity.y);
        if (x != 0)
        {
            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x) * Mathf.Sign(x);
            transform.localScale = s;
        }
        bool grounded = groundCheck != null &&
            Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
        if (grounded && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)))
            body.velocity = new Vector2(body.velocity.x, jumpForce);
    }

    private void OnCollisionEnter2D(Collision2D hit)
    {
        if (((1 << hit.gameObject.layer) & hazardLayer) != 0) Respawn();
    }

    public void Respawn()
    {
        if (spawnPoint == null) { Debug.LogWarning("Spawn point is not assigned."); return; }
        body.velocity = Vector2.zero;
        transform.position = spawnPoint.position;
        onCaught?.Invoke();
    }

    public void SetControlsLocked(bool value) { locked = value; if (locked) body.velocity = Vector2.zero; }
}
