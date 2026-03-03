using UnityEngine;

public class diemTot : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            GameManager.instance.AddScore(5);
            Destroy(gameObject);
        }
    }
}