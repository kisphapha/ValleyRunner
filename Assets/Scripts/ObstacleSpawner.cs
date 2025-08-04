using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public float spawnInterval = 2f;
    public float spawnZ = 20f;
    public float xRange = 3f;
    public float spawnY = 0f;

    private float timer = 0f;
    private bool isPlayerAlive = true;

    //Observer pattern
    void OnEnable()
    {
        ObstacleInteraction.OnPlayerDied += HandlePlayerDeath;
    }

    void OnDisable()
    {
        ObstacleInteraction.OnPlayerDied -= HandlePlayerDeath;
    }
    void HandlePlayerDeath()
    {
        isPlayerAlive = false;
    }

    void Update()
    {
        if (isPlayerAlive)
        {
            timer += Time.deltaTime;

            if (timer >= Mathf.Max(spawnInterval - Time.timeSinceLevelLoad / 100, 0.25f))
            {
                SpawnObstacle();
                timer = 0f;
            }
        }
    }

    void SpawnObstacle()
    {
        float randomX = Random.Range(-xRange, xRange);
        Vector3 spawnPos = new Vector3(randomX, spawnY, spawnZ);
        int index = Random.Range(0, obstaclePrefabs.Length);

        var obj = Instantiate(obstaclePrefabs[index], spawnPos, Quaternion.identity);
        float objWidthScale = 2.5f;
        float objHeightScale = 2.5f;

        Renderer rend = obj.GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            Vector3 visualSize = rend.bounds.size;
            if (visualSize.y <= 0.5f)
            {
                objWidthScale = 4f;
                objHeightScale = 6f;
            }

        }
        obj.transform.localScale = new Vector3(objWidthScale, objHeightScale, 2.5f);


    }
}
