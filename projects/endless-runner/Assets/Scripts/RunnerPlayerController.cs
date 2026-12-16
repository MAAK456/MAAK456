using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RunnerPlayerController : MonoBehaviour
{
    [SerializeField] private float jumpForce = 12f;
    private Rigidbody2D body;
    private bool grounded;

    private void Awake() => body = GetComponent<Rigidbody2D>();

    private void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) ||
             Input.GetKeyDown(KeyCode.UpArrow)) && grounded)
        {
            body.velocity = new Vector2(body.velocity.x, jumpForce);
            grounded = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground")) grounded = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hazard"))
            RunnerGameManager.Instance?.EndRun();
    }
}
