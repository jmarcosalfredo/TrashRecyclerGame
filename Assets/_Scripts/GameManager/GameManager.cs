using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Pontuação")]
    public int score = 0;
    public TextMeshProUGUI scoreText;

    [Header("Configuração de Jogo")]
    public float gameTime = 60f;
    public TextMeshProUGUI timerText;
    public GameOverPanel gameOverPanel;

    [Header("Pause")]
    public GameObject pausePanel;

    [Header("Tutorial")]
    public GameObject tutorialTooltip;

    private float initialGameTime;
    private bool isPaused = false;

    void Start()
    {
        score = 0;
        initialGameTime = gameTime;
        isPaused = false;
        UpdateScoreUI();
        if (gameOverPanel != null) gameOverPanel.gameObject.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (tutorialTooltip != null) tutorialTooltip.SetActive(false);
        Time.timeScale = 1;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && gameTime > 0)
            TogglePause();

        if (!isPaused && gameTime > 0)
        {
            gameTime -= Time.deltaTime;
            UpdateTimerUI();
        }
        else if (!isPaused && gameTime <= 0)
        {
            EndGame();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0 : 1;
        if (pausePanel != null) pausePanel.SetActive(isPaused);
        if (tutorialTooltip != null) tutorialTooltip.SetActive(false);
    }

    public void ResumeGame()
    {
        if (isPaused) TogglePause();
    }

    public void OpenTutorial()
    {
        if (tutorialTooltip != null) tutorialTooltip.SetActive(true);
    }

    public void CloseTutorial()
    {
        if (tutorialTooltip != null) tutorialTooltip.SetActive(false);
    }

    public void AddScore(int amount)
    {
        score += amount;
        AudioManager.Instance?.PlayGain();
        Debug.Log($"[GameManager] +{amount} | Score: {score}");
        UpdateScoreUI();
    }

    public void LoseScore(int amount)
    {
        score -= amount;
        AudioManager.Instance?.PlayLose();
        if (score < 0) score = 0;
        Debug.Log($"[GameManager] -{amount} | Score: {score}");
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Pontos: " + score;
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(gameTime / 60);
            int seconds = Mathf.FloorToInt(gameTime % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    void EndGame()
    {
        gameTime = 0;
        Time.timeScale = 0;
        if (gameOverPanel != null)
            gameOverPanel.Show(score);
        Debug.Log("Fim de Jogo! Pontuação final: " + score);
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
}