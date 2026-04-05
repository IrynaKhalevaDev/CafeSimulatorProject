using UnityEngine;

public class ChefAI : MonoBehaviour
{
    public float speed = 2f;
    public GameObject openedBoxPrefab;

    private Transform targetBox;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (targetBox == null)
        {
            GameObject box = GameObject.FindWithTag("OnTable");
            if (box != null)
                targetBox = box.transform;
        }

        if (targetBox == null) return;

        Vector3 dir = (targetBox.position - rb.position).normalized;

        float stopDistance = 1.5f;

        Vector3 targetPos = targetBox.position - dir * stopDistance;
        targetPos.y = rb.position.y;

        Vector3 newPos = Vector3.MoveTowards(
            rb.position,
            targetPos,
            speed * Time.fixedDeltaTime
        );

        rb.MovePosition(newPos);

        float distanceToBox = Vector3.Distance(rb.position, targetBox.position);

        if (distanceToBox <= stopDistance + 0.1f)
        {
            ProcessBox();
        }
    }

    void ProcessBox()
    {
        if (targetBox == null) return;

        Vector3 spawnPos = targetBox.position + Vector3.up * 0.2f;

        MoneySystem.Instance.AddMoney(10);

        Destroy(targetBox.gameObject);
        Instantiate(openedBoxPrefab, spawnPos, Quaternion.identity);

        targetBox = null;
    }
}
