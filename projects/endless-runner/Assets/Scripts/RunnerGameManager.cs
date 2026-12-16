using UnityEngine;

public class RunnerGameManager : MonoBehaviour
{
    public static RunnerGameManager Instance { get; private set; }
    public bool IsGameOver { get; private set; }
    public int Score { get; private set; }

    [SerializeField] private float pointsPerSecond = 5f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        if (!IsGameOver)
            Score += Mathf.FloorToInt(pointsPerSecond * Time.deltaTime);
    }

    public void EndRun()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        Debug.Log($"Run over — score: {Score}");
        Time.timeScale = 0f;
    }

    public void RestartRun()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;
        }
    }
}
