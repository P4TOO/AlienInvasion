using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManagerScript2 : MonoBehaviour
{
    public static GameManagerScript2 Instance;

    [Header("UI References")]
    public GameObject gameOverUI2;
    public GameObject gameWinUI2;

    [Header("Pause UI")]
    public GameObject pauseScreen2;
    public GameObject statsPanel2;

    [Header("Kill Objective")]
    public int kills = 0;
    [SerializeField] private int killObjective = 10;

    [Header("Events")]
    public UnityEvent onWin;
    public UnityEvent onPause;     // ← NEW
    public UnityEvent onResume;    // ← NEW

    private bool hasEnded = false;
    private bool isPaused = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        if (gameOverUI2 != null) gameOverUI2.SetActive(false);
        if (gameWinUI2 != null) gameWinUI2.SetActive(false);
        if (pauseScreen2 != null) pauseScreen2.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !hasEnded)
        {
            if (!isPaused)
                PauseGame();
            else
                ResumeGame();
        }
    }

    // ---------------------------- PAUSE SYSTEM ----------------------------
    private void PauseGame()
    {
        isPaused = true;

        onPause?.Invoke();    // ← FIRE EVENT

        if (statsPanel2 != null)
            statsPanel2.SetActive(false);

        if (pauseScreen2 != null)
            pauseScreen2.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;

        onResume?.Invoke();   // ← FIRE EVENT

        if (statsPanel2 != null)
            statsPanel2.SetActive(true);

        if (pauseScreen2 != null)
            pauseScreen2.SetActive(false);

        Time.timeScale = 1f;
    }

    // ---------------------------- PLAYER DIES ----------------------------
    public void PlayerDied()
    {
        if (hasEnded) return;
        hasEnded = true;

        Debug.Log("Game Over!");

        if (gameOverUI2 != null)
            gameOverUI2.SetActive(true);
    }

    // ---------------------------- ADD KILL ----------------------------
    public void AddKill()
    {
        if (hasEnded) return;

        kills++;
        Debug.Log("Total Kills: " + kills);

        if (kills >= killObjective)
        {
            WinGame();
        }
    }

    // ---------------------------- WIN ----------------------------
    private void WinGame()
    {
        if (hasEnded) return;
        hasEnded = true;

        Debug.Log("WIN!");

        if (gameWinUI2 != null)
            gameWinUI2.SetActive(true);

        onWin?.Invoke();

        Time.timeScale = 0f;
    }

    // ---------------------------- BUTTONS ----------------------------
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void NextMission()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(2);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
