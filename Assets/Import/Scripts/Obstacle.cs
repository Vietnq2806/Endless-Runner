using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float leftBoundary = -10f; // Left boundary for the obstacle
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        MoveObstacle();
        FaceLeft();
    }
    private void MoveObstacle()
    {
        transform.position += Vector3.left * GameManager.instance.GetGameSpeed() * Time.deltaTime;
        if(transform.position.x < leftBoundary)
        {
            Destroy(gameObject); // Destroy the obstacle if it goes beyond the left boundary
        }
    }
    private void FaceLeft()
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * -1;
        transform.localScale = scale;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.instance.GameOver(); // Call the GameOver method from GameManager
            gameObject.SetActive(false); // Deactivate the obstacle instead of destroying it
        }
    }
}
