using UnityEngine;

public class RunnerObstacle : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private float destroyX = -14f;

    private void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime, Space.World);
        if (transform.position.x < destroyX) Destroy(gameObject);
    }

    public void SetSpeed(float value) => speed = Mathf.Max(0f, value);
}
