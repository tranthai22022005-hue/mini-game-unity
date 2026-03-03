using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverUI;
    public GameObject youWinUI;
    public GameObject restartButton;

    public int winScore = 10;

    private bool isGameEnded = false;

    void Start()
    {
        gameOverUI.SetActive(false);
        youWinUI.SetActive(false);
        restartButton.SetActive(false);
    }

    public void CheckWin(int currentScore)
    {
        if (isGameEnded) return;

        if (currentScore >= winScore)
        {
            YouWin();
        }
    }

    public void GameOver()
    {
        if (isGameEnded) return;

        isGameEnded = true;

        gameOverUI.SetActive(true);
        restartButton.SetActive(true);

        Time.timeScale = 0f;
    }

    public void YouWin()
    {
        if (isGameEnded) return;

        isGameEnded = true;

        youWinUI.SetActive(true);
        restartButton.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}