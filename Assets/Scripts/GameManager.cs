using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Health Components")]
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] BossHealth bossHealth;

    [Header("UI Panels")]
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] GameObject victoryPanel;

    [Header("Player Components")]
    [SerializeField] PlayerController playerController;
    [SerializeField] PlayerShooting playerShooting;

    bool gameEnded;

    void Start()
    {
        Time.timeScale = 1f;

        gameOverPanel.SetActive(false);
        victoryPanel.SetActive(false);
    }

    void Update()
    {
        if (gameEnded)
            return;

        // Check if the player has died.
        if (playerHealth.IsDead)
        {
            GameOver();
        }
        // Check if the boss has been defeated.
        else if (bossHealth.IsDead)
        {
            Victory();
        }
    }

    void GameOver()
    {
        gameOverPanel.SetActive(true);

        EndGame();

        Debug.Log("Game Over!");
    }

    void Victory()
    {
        victoryPanel.SetActive(true);

        EndGame();

        Debug.Log("Victory!");
    }

    void EndGame()
    {
        gameEnded = true;

        // Disable player movement and shooting.
        playerController.enabled = false;
        playerShooting.enabled = false;

        // Pause the game.
        Time.timeScale = 0f;

        // Allow the player to click buttons.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
