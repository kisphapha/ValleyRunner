using UnityEngine;
using UnityEngine.Animations.Rigging;

public class RunnerMovement : MonoBehaviour
{
    //public float forwardSpeed = 5f;
    public float strafeSpeed = 5f;
    private RigBuilder rigBuilder;
    private float scoreTimer;
    private bool isPlayerAlive = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigBuilder = GetComponent<RigBuilder>();
        if (rigBuilder != null)
        {
            rigBuilder.layers[0].active = true;

        }
        //animator.Play("RunForward");

    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right
        Vector3 move = new Vector3(horizontal * strafeSpeed * Time.deltaTime, 0, 0);
        transform.Translate(move, Space.World);

        // Optional boundary clamp
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -4f, 4f);
        transform.position = pos;

        //Scoring
        if (isPlayerAlive)
        {
            scoreTimer += Time.deltaTime;
            if (scoreTimer > 1f)
            {
                scoreTimer = 0f;
                ScoreManager.Instance.GainScore(30);
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                UIManager.Instance.Pause(true);
            }
        }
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
