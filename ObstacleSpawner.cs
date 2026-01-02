using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;

    public float minY = -3f;
    public float maxY = 3f;

    public float minSpawnTime = 1f;
    public float maxSpawnTime = 2f;

    private float nextSpawnTime;
    private float baseMinSpawnTime;
    private float baseMaxSpawnTime;
    private float speedMultiplier = 1f;

    void Start()
    {
        baseMinSpawnTime = minSpawnTime;
        baseMaxSpawnTime = maxSpawnTime;
        SetNextSpawnTime();
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnObstacle();
            SetNextSpawnTime();
        }
    }

    void SpawnObstacle()
    {
        float randomY = Random.Range(minY, maxY);
        
        Vector3 spawnPosition = new Vector3(transform.position.x, randomY, 0);

        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
    }

    void SetNextSpawnTime()
    {
        float adjustedMinTime = baseMinSpawnTime / speedMultiplier;
        float adjustedMaxTime = baseMaxSpawnTime / speedMultiplier;

        adjustedMinTime = Mathf.Max(adjustedMinTime, 0.3f);
        adjustedMaxTime = Mathf.Max(adjustedMaxTime, 0.5f);
        
        float randomWaitTime = Random.Range(adjustedMinTime, adjustedMaxTime);
        nextSpawnTime = Time.time + randomWaitTime;
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = multiplier;
        if (nextSpawnTime > Time.time)
        {
            SetNextSpawnTime();
        }
    }
}