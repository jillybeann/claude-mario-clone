using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int value = 100;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.Instance.AddScore(value);
        GameManager.Instance.AddCoin();
        Destroy(gameObject);
    }
}
