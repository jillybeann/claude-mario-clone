using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    [SerializeField] private int lives = 3;
    [SerializeField] private int score = 0;
    [SerializeField] private int coins = 0;

    [Header("Respawn")]
    [SerializeField] private float respawnDelay = 1.5f;

    public int Lives => lives;
    public int Score => score;
    public int Coins => coins;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddScore(int amount)
    {
        score += amount;
        UIManager.Instance?.UpdateScore(score);
    }

    public void AddCoin()
    {
        coins++;
        UIManager.Instance?.UpdateCoins(coins);

        if (coins >= 100)
        {
            coins -= 100;
            lives++;
            UIManager.Instance?.UpdateLives(lives);
        }
    }

    public void OnPlayerDied()
    {
        lives--;
        UIManager.Instance?.UpdateLives(lives);

        if (lives <= 0)
            Invoke(nameof(GameOver), respawnDelay);
        else
            Invoke(nameof(RestartLevel), respawnDelay);
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void GameOver()
    {
        lives = 3;
        score = 0;
        coins = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LevelComplete()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next >= SceneManager.sceneCountInBuildSettings)
            next = 0;
        SceneManager.LoadScene(next);
    }
}
