using System.Linq;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class ObstacleInteraction : MonoBehaviour
{
    private Animator animator;
    private RigBuilder rigBuilder;
    private Rigidbody[] rigidbodies;
    private Rigidbody mainRigidBody;

    private bool isDead = false;

    public GameObject gun;

    public int maxHealth = Constant.PLAYER_MAX_HEALTH;
    private int health = 0;

    public float immunityDuration = 1.5f;
    public bool isImmune = false;
    public AudioClip playerHurt;
    public static event System.Action OnPlayerDied;

    private void Start()
    {
        animator = GetComponent<Animator>();
        rigBuilder = GetComponent<RigBuilder>();

        mainRigidBody = GetComponent<Rigidbody>();
        rigidbodies = GetComponentsInChildren<Rigidbody>().Where(rb => rb != mainRigidBody)
                        .ToArray();

        SetRagdollActive(false);

        health = maxHealth;
    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("aaa");

        if (isImmune) return;

        if (other.CompareTag("Obstacles"))
        {

            StartCoroutine(RollAndImmunity());
        }
    }

    System.Collections.IEnumerator RollAndImmunity()
    {
        if (isDead)
        {
            yield break;
        }

        Debug.Log("Ouch");
        health -= 1;
        isImmune = true;
        AudioManager.Instance.PlaySFX(playerHurt);

        UIManager.Instance.healthBarUI.UpdateHeart(health);
        HitFlash.Instance.FlashRed(0.5f);

        if (health == 0)
        {
            Die();
            yield break;
        }

        if (animator != null)
        {
            animator.Play("RollForward");
        }
        if (rigBuilder != null)
        {
            rigBuilder.layers[0].active = false;
        }
        if (gun != null)
        {
            gun.SetActive(false);
        }
        // Wait for animation to finish (adjust to your roll duration)
        yield return new WaitForSeconds(1.2f);

        if (animator != null)
        {
            animator.Play("RunForward"); // return to running
        }
        if (rigBuilder != null)
        {
            rigBuilder.layers[0].active = true;
        }
        if (gun != null)
        {
            gun.SetActive(true);
        }

        // Keep immune for remaining duration
        yield return new WaitForSeconds(immunityDuration - 1.2f);
        isImmune = false;
    }

    public void SetRagdollActive(bool isActive)
    {
        animator.enabled = !isActive;

        foreach (var rb in rigidbodies)
        {
            rb.isKinematic = !isActive;
            rb.detectCollisions = isActive;
        }
    }

    void Die()
    {
        isDead = true;
        SetRagdollActive(true);

        if (gun != null)
            gun.SetActive(false);
        
        if (animator != null)
            animator.enabled = false;

        if (rigBuilder != null)
            rigBuilder.enabled = false;

        // Optional: add force to body
        Rigidbody hips = GetComponentInChildren<Rigidbody>();
        hips.AddForce(Vector3.back * 5f, ForceMode.Impulse);

        OnPlayerDied?.Invoke();
        UIManager.Instance.GameOver(3f);
    }
}
