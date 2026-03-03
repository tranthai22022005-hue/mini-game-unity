using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float tocDo = 10f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float huong = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(huong * tocDo, 0f);

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -8.5f, 8.5f);
        transform.position = pos;
    }

    // 👇 CHẠM BOM = GAME OVER
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Xau"))
        {
            FindFirstObjectByType<GameOverManager>().GameOver();
        }
    }
}