using System.Collections.Generic;
using UnityEngine;

public class HealthBarUI : MonoBehaviour
{
    public GameObject heartIconPrefab; // Assign your bullet sprite prefab
    public int maxHeart = Constant.PLAYER_MAX_HEALTH;

    private List<GameObject> heartIcons = new List<GameObject>();

    public void Init()
    {
        // Clear old hearts
        foreach (Transform child in gameObject.transform)
        {
            Destroy(child.gameObject);
        }

        heartIcons.Clear();

        // Create full heart icons
        for (int i = 0; i < maxHeart; i++)
        {
            GameObject icon = Instantiate(heartIconPrefab, gameObject.transform);
            heartIcons.Add(icon);
        }
    }

    public void UpdateHeart(int currentHeart)
    {
        for (int i = 0; i < heartIcons.Count; i++)
        {
            heartIcons[i].SetActive(i < currentHeart);
        }
    }
}
