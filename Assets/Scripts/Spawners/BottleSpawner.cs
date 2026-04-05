using UnityEngine;

public class BottleSpawner : MonoBehaviour
{
    public GameObject bottlePrefab;
    public Transform spawnPoint;

    public float interval = 15f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            SpawnBottle();
            timer = 0f;
        }
    }

    void SpawnBottle()
    {
        if (bottlePrefab == null || spawnPoint == null) return;

        Vector3 pos = spawnPoint.position + Vector3.up * 0.2f;

        Instantiate(bottlePrefab, pos, Random.rotation);
    }
}