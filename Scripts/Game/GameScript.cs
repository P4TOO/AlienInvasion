using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    public static GameManagerScript Instance;

    [Header("UI References")]
    public GameObject gameOverUI;
    public GameObject gameWinUI;

    [Header("Pause UI")]
    public GameObject pauseScreen;
    public GameObject statsPanel;

    [Header("Events")]
    public UnityEvent onWin;

    [Header("Pause Events")]           // ← NEW
    public UnityEvent onPause;         // ← NEW
    public UnityEvent onResume;        // ← NEW

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        if (gameOverUI != null) gameOverUI.SetActive(false);
        if (gameWinUI != null) gameWinUI.SetActive(false);
        if (pauseScreen != null) pauseScreen.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!IsPaused)
                PauseGame();
            else
                ResumeGame();
        }
    }

    private void PauseGame()
    {
        IsPaused = true;

        if (statsPanel != null) statsPanel.SetActive(false);
        if (pauseScreen != null) pauseScreen.SetActive(true);

        Time.timeScale = 0f;

        onPause?.Invoke();   // ← FIRE EVENT
    }

    public void ResumeGame()
    {
        IsPaused = false;

        if (statsPanel != null) statsPanel.SetActive(true);
        if (pauseScreen != null) pauseScreen.SetActive(false);

        Time.timeScale = 1f;

        onResume?.Invoke();   // ← FIRE EVENT
    }

    public void gameOver()
    {
        Debug.Log("Game Over!");

        if (gameOverUI != null)
            gameOverUI.SetActive(true);
    }

    public void gameWin()
    {
        Debug.Log("Mission Complete!");

        if (gameWinUI != null)
            gameWinUI.SetActive(true);

        onWin?.Invoke();

        Time.timeScale = 0f;
    }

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
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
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
