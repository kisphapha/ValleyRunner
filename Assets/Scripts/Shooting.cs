using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class Shooting : MonoBehaviour
{
    public GameObject bullet;
    public int maxAmmo = 10;
    public float maxReloadingTime = 3f;

    private int currentAmmo = 0;
    private bool isLoading = false;

    public float bulletSpeed = 5f;
    public float coolDown = 0.5f;
    public AudioClip shootClip;

    private float coolDownTimer = 0f;
    private bool canShoot = true;
    private ObstacleInteraction obstacleInteraction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        currentAmmo = maxAmmo;
        obstacleInteraction = GetComponent<ObstacleInteraction>();
    }
    // Update is called once per frame
    void Update()
    {
        if (!canShoot)
        {
            coolDownTimer += Time.deltaTime;
            if (coolDownTimer > coolDown)
            {
                coolDownTimer = 0;
                canShoot = true;
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) && bullet != null 
            && !isLoading
            && canShoot 
            && obstacleInteraction != null && !obstacleInteraction.isImmune)
        {
            var obj = Instantiate(bullet, transform.position + new Vector3(0f, 1.4f ,1.2f), Quaternion.identity);
            var behavior = obj.GetComponent<BulletBehavior>();
            if (behavior != null)
            {
                behavior.speed = bulletSpeed;
                canShoot = false;
                currentAmmo -= 1;
                AudioManager.Instance.PlaySFX(shootClip);
                UIManager.Instance.ammoUI.UpdateAmmo(currentAmmo);
                if (currentAmmo == 0)
                {
                    StartCoroutine(Reload());
                }
            }
            //Rigidbody bulletRigidbody = bullet.GetComponent<Rigidbody>();
            //if (bulletRigidbody != null)
            //{
            //    bulletRigidbody.linearVelocity = transform.forward * bulletSpeed;
            //}

        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(Reload());
        }
    }

    IEnumerator Reload()
    {
        isLoading = true;
        UIManager.Instance.ShowReloadUI();

        float elapsed = 0f;

        while (elapsed < maxReloadingTime)
        {
            elapsed += Time.deltaTime;
            UIManager.Instance.UpdateReloadProgress(elapsed / maxReloadingTime);
            yield return null;
        }

        currentAmmo = maxAmmo;
        UIManager.Instance.HideReloadUI();
        UIManager.Instance.ammoUI.UpdateAmmo(currentAmmo);
        isLoading = false;
        //reloadProgressBar.fillAmount = 0f;
    }
}
