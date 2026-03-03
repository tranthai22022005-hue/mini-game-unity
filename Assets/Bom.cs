using UnityEngine;

public class BomXau : MonoBehaviour
{
    private bool hit = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hit) return;

        if (other.CompareTag("Player"))
        {
            hit = true;

            GameManager.instance.AddScore(-5);
            Destroy(gameObject);
        }
    }
}