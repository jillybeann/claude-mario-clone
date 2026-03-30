using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private TextMeshProUGUI livesText;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void UpdateScore(int score) => scoreText.text = $"Score: {score}";
    public void UpdateCoins(int coins) => coinsText.text = $"x{coins}";
    public void UpdateLives(int lives) => livesText.text = $"x{lives}";
}
