using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private Transform playerTransform;
    [SerializeField] private TextMeshProUGUI scoreText,finalScoreText,highScoreText,coinText;
    [SerializeField] GameObject gameOverPanel;

    [SerializeField] private float scoreMultiplier = 10f;
    private float startZ;
    private int currentScore;
    private int highScore;
    private int coinCount;
    private const string HighScoreKey = "RunnerHighScore";
    public bool IsGameOver { get; private set; }

    private void Awake()
    {
        if(Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    private void Start()
    {
        Time.timeScale = 1f;
        IsGameOver = false;
        startZ = playerTransform.position.z;
        coinCount = 0;
        coinText.text = "0";
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        gameOverPanel.SetActive(false);
    }
    private void Update()
    {
        if (IsGameOver) return;
        float distance = playerTransform.position.z - startZ;
        currentScore = Mathf.FloorToInt(distance * scoreMultiplier);
        scoreText.text = currentScore.ToString();
    }

    public void AddCoin(int amount = 1)
    {
        if (IsGameOver) return;
        coinCount += amount;
        coinText.text = coinCount.ToString();
    }
    public void TriggerGameOver()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        Time.timeScale = 0f;

        if (AdManager.Instance != null) {
            AdManager.Instance.TryShowInterstitalEveryThreeDeaths();
        }

        if(currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }

        scoreText.gameObject.SetActive(false);
        gameOverPanel.SetActive(true);
        finalScoreText.text = $"Score: {currentScore}";
        highScoreText.text = $"High Score: {highScore}";
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    public void DoubleCoinWithAd()
    {
        if(AdManager.Instance == null) return;

        AdManager.Instance.ShowRewardedAd(() =>
        {
            coinCount *= 2;
            coinText.text = coinCount.ToString();
            finalScoreText.text = "SKOR: " + currentScore + " | ALTIN: " + coinCount;
        });
    }
}
