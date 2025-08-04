using System.Collections.Generic;
using UnityEngine;

public class AmmoUI : MonoBehaviour
{
    public GameObject bulletIconPrefab; // Assign your bullet sprite prefab
    public int maxAmmo = 10;

    private List<GameObject> bulletIcons = new List<GameObject>();

    public void Init()
    {
        // Clear old bullets
        foreach (Transform child in gameObject.transform)
        {
            Destroy(child.gameObject);
        }

        bulletIcons.Clear();

        // Create full bullet icons
        for (int i = 0; i < maxAmmo; i++)
        {
            GameObject icon = Instantiate(bulletIconPrefab, gameObject.transform);
            bulletIcons.Add(icon);
        }
    }

    public void UpdateAmmo(int currentAmmo)
    {
        for (int i = 0; i < bulletIcons.Count; i++)
        {
            bulletIcons[i].SetActive(i < currentAmmo);
        }
    }
}
