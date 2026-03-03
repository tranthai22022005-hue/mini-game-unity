using UnityEngine;

public class TuHuy : MonoBehaviour
{
	void Update()
	{
		if (transform.position.y < -5f)  // Rơi quá dưới
			Destroy(gameObject);
	}
}