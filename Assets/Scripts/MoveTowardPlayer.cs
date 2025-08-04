using UnityEngine;

public class MoveTowardPlayer : MonoBehaviour
{
    private float moveSpeed = Constant.INITIAL_SPEED;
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
            transform.position += (moveSpeed + Time.timeSinceLevelLoad / 5) * Time.deltaTime * Vector3.back;

            if (transform.position.z < -30f)
            {
                Destroy(gameObject);
            }
        }
    }

    
}
