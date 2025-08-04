using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public float range = 50f;

    public float speed = 5f;

    public GameObject impactPrefab;

    public AudioClip hitClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        if (transform.position.z > range)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacles"))
        {
            var obstacle = other.gameObject.GetComponent<ObstacleDestroy>();
            if (obstacle != null)
            {
                obstacle.TakeDamage(1);
            }
            if (impactPrefab != null)
            {
                Instantiate(impactPrefab, transform.position, Quaternion.identity);
            }
            AudioManager.Instance.PlaySFX(hitClip);
            Destroy(gameObject);
            
        }
    }

}
