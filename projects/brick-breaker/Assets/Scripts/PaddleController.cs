using UnityEngine;

public class PaddleController : MonoBehaviour
{
    [SerializeField] private float speed = 9f;
    [SerializeField] private float horizontalLimit = 7.5f;
    [SerializeField] private BreakerBall ball;

    private void Update()
    {
        float input = Input.GetAxisRaw("Horizontal");
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x + input * speed * Time.deltaTime,
                                 -horizontalLimit, horizontalLimit);
        transform.position = position;

        if (ball != null && Input.GetKeyDown(KeyCode.Space))
            ball.Launch();
    }
}
