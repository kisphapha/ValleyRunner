using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public class FallenTree : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //if (hasRotated) return;
        //hasRotated = true;

        // Random rotation around Y-axis (vertical)
        float randomY = Random.Range(0f,1f) < 0.5 ? Random.Range(120f, 240f) : Random.Range(-60f, 60f);
        transform.Rotate(Vector3.up, randomY);

        // Choose a horizontal axis: lay tree down to left or forward
        Vector3 axis = Random.value > 0.5f ? Vector3.right : Vector3.forward;

        // Get height of the object
        float height = GetComponent<Renderer>().bounds.size.y;

        // Rotate to lay flat
        transform.Rotate(axis, 90f);

        // Offset to simulate center pivot
        transform.position -= axis * (height / 2f);
    }
}
