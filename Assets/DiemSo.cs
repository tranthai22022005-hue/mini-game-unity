using UnityEngine;
using TMPro;

public class DiemSo : MonoBehaviour
{
    public int diem = 0;
    public TextMeshProUGUI textDiem;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Tot"))
        {
            diem += 2;
            Destroy(other.gameObject);
            Debug.Log("Hứng CÁ TỐT + 2 → " + diem);

            // 👇 KIỂM TRA WIN
            FindFirstObjectByType<GameOverManager>().CheckWin(diem);
        }
        else if (other.CompareTag("Xau"))
        {
            diem -= 5;
            Destroy(other.gameObject);
            Debug.Log("Hứng BOM XẤU -5 → " + diem);
        }

        if (textDiem != null)
            textDiem.text = "Diem: " + diem;
    }
}