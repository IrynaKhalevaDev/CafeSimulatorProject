using UnityEngine;

public class KitchenPollution : MonoBehaviour
{
    public float pollutionPerTick = 1f;
    public float interval = 5f;

    public GameObject trashPrefab;
    public Transform spawnPoint;

    private float timer;

    void Update()
    {
        if (PollutionSystem.Instance.waterStationActive) return;

        timer += Time.deltaTime;

        if (timer >= interval)
        {
            AddPollution();
            SpawnTrash();
            timer = 0f;
        }
    }

    void AddPollution()
    {
        PollutionSystem.Instance.AddPollution(pollutionPerTick);
    }

    void SpawnTrash()
    {
        if (trashPrefab == null || spawnPoint == null) return;

        Vector3 pos = spawnPoint.position + Vector3.up * 0.2f;

        Instantiate(trashPrefab, pos, Random.rotation);
    }
}
