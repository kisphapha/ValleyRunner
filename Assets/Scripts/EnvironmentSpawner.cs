
using UnityEngine;

public class EnvironmentSpawner : MonoBehaviour
{
    public GameObject[] hills;
    public GameObject[] trees;
    public GameObject[] decorations;
    public float spawnZ = 20f;
    public float xRange = 3f;
    public float spawnY = 0f;
    public float treeOffset = 1f;

    private float hillLength = 8f;
    private float distanceMoved = 0f;
    private bool isPlayerAlive = true;

    
    private void Start()
    {
        InitEnvironment();
    }
    void Update()
    {
        if (isPlayerAlive)
        {
            float frameMove = (Constant.INITIAL_SPEED + Time.timeSinceLevelLoad / 5) * Time.deltaTime;
            distanceMoved += frameMove;

            if (distanceMoved >= hillLength)
            {
                SpawnHill();
                if (Random.Range(0f, 1f) < 0.85f)
                {
                    SpawnTree();
                }
                distanceMoved -= hillLength;
            }

            if (Random.Range(0f,1f) < 0.02f)
            {
                SpawnDecoration();
            }
        }
        

    }
    void InitEnvironment()
    {
        int totalHills = (int)Mathf.Ceil(Mathf.Abs(spawnZ + 30f) / 8.0f);
        Debug.Log(totalHills);
        for (int i = 0; i < totalHills; i++)
        {
            var z = spawnZ - i * 8.0f;
            SpawnHill(z);
            if (Random.Range(0f,1f) < 0.85f)
            {
                SpawnTree(z);
            }
        }
        for (int i = -30; i < spawnZ; i++)
        {
            if (Random.Range(0f, 1f) < 0.4f)
            {
                SpawnDecoration(i);
            }
        }

    }
    void SpawnHill(float? z = null)
    {
       

        for (var i = -1; i <= 1; i++)
        {
            if (i == 0) continue;

            Vector3 spawnPos = new Vector3(xRange * i, spawnY, z ?? spawnZ);
            int index = Random.Range(0, hills.Length);

            var stone = Instantiate(hills[index], spawnPos, Quaternion.identity);

            Renderer rend = stone.GetComponentInChildren<Renderer>();
            if (rend != null)
            {
                Vector3 visualSize = rend.bounds.size;
                var scaleFactorX = 12.0f / visualSize.x;
                var scaleFactorY = Random.Range(10f, 15.0f) / visualSize.y;
                var scaleFactorZ = 12.0f / visualSize.z;
                stone.transform.localScale = new Vector3(scaleFactorX, scaleFactorY, scaleFactorZ);

            }
        }

        

    }

    void SpawnTree(float? z = null)
    {
        var x = Random.Range(0f, 1f) < 0.5 ? xRange - treeOffset : -xRange + treeOffset;
        Vector3 spawnPos = new Vector3(x, spawnY, z ?? spawnZ);
        int index = Random.Range(0, trees.Length);

        var tree = Instantiate(trees[index], spawnPos, Quaternion.identity);
        tree.transform.localScale = new Vector3(2f, 5.0f, 2f);

    }

    void SpawnDecoration(float? z = null)
    {
        float randomX = Random.Range(-xRange, xRange);
        Vector3 spawnPos = new Vector3(randomX, spawnY, z ?? spawnZ);
        int index = Random.Range(0, decorations.Length);

        var obj = Instantiate(decorations[index], spawnPos, Quaternion.identity);
        obj.transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);
    }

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
}
