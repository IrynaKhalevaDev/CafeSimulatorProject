using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    public GameObject customerPrefab;
    public float spawnInterval = 5f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnCustomer();
            timer = 0f;
        }
    }

    void SpawnCustomer()
    {
        GameObject obj = Instantiate(customerPrefab, transform.position, Quaternion.identity);

        CustomerAI ai = obj.GetComponent<CustomerAI>();

        CustomerQueue.Instance.AddCustomer(ai);
    }
}