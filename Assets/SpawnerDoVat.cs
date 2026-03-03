using UnityEngine;

public class Spawner : MonoBehaviour
{
	public GameObject caTotPrefab;      // Kéo Ca Tot prefab vào đây
	public GameObject bomPrefab;        // Kéo bom prefab vào đây
	public Transform rightLimit;        // Kéo RightLimit object vào đây
	public float spawnInterval = 1.5f;  // Thời gian giữa các lần spawn

	void Start()
	{
		InvokeRepeating("SpawnItem", 1f, spawnInterval);
	}

	void SpawnItem()
	{
		{
			float randomX = Random.Range(-8f, 9f);
			Vector3 pos = new Vector3(randomX, transform.position.y, 0);  // Y từ Spawner
			Instantiate(Random.value > 0.5f ? caTotPrefab : bomPrefab, pos, Quaternion.identity);
		}

	}
}