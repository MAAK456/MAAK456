using UnityEngine;

public class SpaceGameManager : MonoBehaviour
{
    public static SpaceGameManager Instance { get; private set; }

    [SerializeField] private int startingLives = 3;
    private int lives;
    private int score;

    public int Score => score;
    public int Lives => lives;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        lives = startingLives;
    }

    public void AddScore(int amount) => score += Mathf.Max(0, amount);

    public void PlayerHit()
    {
        lives = Mathf.Max(0, lives - 1);
        if (lives == 0)
            Debug.Log($"Game Over — final score: {score}");
    }
}
