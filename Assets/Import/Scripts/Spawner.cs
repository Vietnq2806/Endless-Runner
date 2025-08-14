using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] obstacles;
    [SerializeField] private Transform lowpos;
    private float timer = 0f;
    [SerializeField] private float spawnRate = 2f;
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            SpawnObstacle();
            timer = 0;
        }
    }
    private void SpawnObstacle()
    {
        int index = Random.Range(0, obstacles.Length);
        if (index == 0 || index ==1)
        {
            GameObject obstacle = Instantiate(obstacles[index], lowpos.position, Quaternion.identity);
        }
    }
}
