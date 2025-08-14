using UnityEngine;

public class PlayerCollsion : MonoBehaviour
{
    private GameManager gameManager;
    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
           Debug.Log("Hit Coin");
            Destroy(collision.gameObject);
        }
    }
}
