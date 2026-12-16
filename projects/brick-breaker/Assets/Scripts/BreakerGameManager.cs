using UnityEngine;

public class BreakerGameManager : MonoBehaviour
{
    public static BreakerGameManager Instance { get; private set; }
    public int Score { get; private set; }
    public int Lives { get; private set; } = 3;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void AddScore(int amount) => Score += Mathf.Max(0, amount);

    public void LoseLife()
    {
        Lives = Mathf.Max(0, Lives - 1);
        if (Lives == 0)
            Debug.Log($"Game Over — final score: {Score}");
    }
}
