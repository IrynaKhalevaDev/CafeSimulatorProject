using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
    public GameObject boxPrefab;
    public Transform spawnPoint;
    public float spawnDelay = 10f;

    private GameObject currentBox;
    private float timer;

    void Start()
    {
        SpawnBox();
    }

    void Update()
    {
        if (currentBox == null)
        {
            timer += Time.deltaTime;

            if (timer >= spawnDelay)
            {
                SpawnBox();
                timer = 0f;
            }
        }
    }

    void SpawnBox()
    {
        currentBox = Instantiate(boxPrefab, spawnPoint.position, Quaternion.identity);
    }

    public void BoxTaken()
    {
        currentBox = null;
    }
}
