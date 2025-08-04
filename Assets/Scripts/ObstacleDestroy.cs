using UnityEngine;

public class ObstacleDestroy : MonoBehaviour
{
    public GameObject explosion;
    public float maxHp = 1f;
    public int scoreEarned = 100;

    private float hp = 1f;

    public float explosionSize = 1f;
    public AudioClip explosionClip;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hp = maxHp;
    }

    
    public void TakeDamage(int amount)
    {
        hp -= amount;

        if (hp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (explosion != null)
        {
            var exp = Instantiate(explosion, transform.position, Quaternion.identity);
            exp.transform.localScale = new Vector3(explosionSize, explosionSize, explosionSize);
            AudioManager.Instance.PlaySFX(explosionClip);
        }

        ScoreManager.Instance.GainScore(scoreEarned);
        Destroy(gameObject);
    }
}
