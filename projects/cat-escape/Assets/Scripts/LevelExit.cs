using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class LevelExit : MonoBehaviour
{
    public UnityEvent onLevelCompleted;
    private void Reset() { GetComponent<Collider2D>().isTrigger = true; }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<CatEscapeController>() == null) return;
        onLevelCompleted?.Invoke();
        Debug.Log("Level completed!");
    }
}
