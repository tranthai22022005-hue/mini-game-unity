using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public float timeLeft = 60f;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;

    public GameOverManager gameOverManager;

    private bool isGameEnded = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (scoreText == null)
            scoreText = GameObject.Find("Text (TMP)").GetComponent<TextMeshProUGUI>();

        if (timeText == null)
            timeText = GameObject.Find("ThoiGianText").GetComponent<TextMeshProUGUI>();

        UpdateUI();
    }

    void Update()
    {
        if (isGameEnded) return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0)
        {
            timeLeft = 0;
            EndGame(false); // thua vì hết thời gian
        }

        UpdateUI();
    }

    public void AddScore(int amount)
    {
        if (isGameEnded) return;

        score += amount;
        UpdateUI();

        gameOverManager.CheckWin(score);
    }

    void UpdateUI()
    {
        scoreText.text = "Điểm: " + score;
        timeText.text = "Thời gian: " + Mathf.Ceil(timeLeft);
    }

    public void EndGame(bool win)
    {
        if (isGameEnded) return;

        isGameEnded = true;

        if (win)
            gameOverManager.YouWin();
        else
            gameOverManager.GameOver();
    }

    // ⭐ HÀM RESTART CHO NÚT
    public void RestartGame()
    {
        Time.timeScale = 1f; // chạy lại thời gian
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}