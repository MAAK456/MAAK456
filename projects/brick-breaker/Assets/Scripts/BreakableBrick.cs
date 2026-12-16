using UnityEngine;

public class BreakableBrick : MonoBehaviour
{
    [SerializeField] private int hitsToBreak = 1;
    [SerializeField] private int points = 100;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<BreakerBall>() == null) return;
        hitsToBreak--;
        if (hitsToBreak > 0) return;

        BreakerGameManager.Instance?.AddScore(points);
        Destroy(gameObject);
    }
}
