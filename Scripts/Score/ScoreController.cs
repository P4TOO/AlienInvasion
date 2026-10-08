using UnityEngine;
using UnityEngine.Events;

public class ScoreController : MonoBehaviour
{
    public UnityEvent OnScoreChanged;
    public int Score { get; private set; }

    [SerializeField] private int winScore = 500;   // Match GameManager scoreObjective

    public void AddScore(int amount)
    {
        Score += amount;
        OnScoreChanged?.Invoke();

        // --- Check win condition ---
        if (Score >= winScore)
        {
            if (GameManagerScript.Instance != null)
            {
                GameManagerScript.Instance.gameWin();
            }
            else
            {
                Debug.LogWarning("No GameManagerScript instance found in scene.");
            }
        }
    }
}