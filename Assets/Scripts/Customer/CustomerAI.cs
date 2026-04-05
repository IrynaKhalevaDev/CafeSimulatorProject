using UnityEngine;

public class CustomerAI : MonoBehaviour
{
    public Transform[] queuePoints;
    public Transform exitPoint;
    public Transform benchPoint;

    public GameObject trashPrefab;

    public float speed = 2f;

    private int queueIndex;
    private float waitTimer = 2f;

    private enum State
    {
        GoingToQueue,
        Waiting,
        GoingToBench,
        Sitting,
        GoingToExit
    }

    private State state = State.GoingToQueue;

    private float sitTimer = 5f;

    private bool willDropTrash;
    private float dropDistance;
    private bool hasDroppedTrash = false;
    private Vector3 startMovePosition;

    public void SetQueueIndex(int index)
    {
        queueIndex = index;
    }

    void Update()
    {
        switch (state)
        {
            case State.GoingToQueue:
                MoveTo(queuePoints[queueIndex].position);

                if (Reached(queuePoints[queueIndex].position))
                {
                    state = State.Waiting;
                }
                break;

            case State.Waiting:
                if (queueIndex == 0)
                {
                    waitTimer -= Time.deltaTime;

                    if (waitTimer <= 0f)
                    {
                        Serve();
                    }
                }
                break;

            case State.GoingToBench:
                MoveWithTrash(benchPoint.position);

                if (Reached(benchPoint.position))
                {
                    state = State.Sitting;
                }
                break;

            case State.Sitting:
                sitTimer -= Time.deltaTime;

                if (sitTimer <= 0f)
                {
                    StartExit();
                }
                break;

            case State.GoingToExit:
                MoveWithTrash(exitPoint.position);

                if (Reached(exitPoint.position))
                {
                    Destroy(gameObject);
                }
                break;
        }
    }

    void MoveTo(Vector3 target)
    {
        Vector3 current = transform.position;
        target.y = current.y;

        Vector3 dir = (target - current).normalized;

        transform.position += dir * speed * Time.deltaTime;

        if (dir != Vector3.zero)
            transform.forward = dir;
    }

    void MoveWithTrash(Vector3 target)
    {
        MoveTo(target);

        if (!willDropTrash || hasDroppedTrash) return;

        float traveled = Vector3.Distance(startMovePosition, transform.position);

        if (traveled >= dropDistance)
        {
            DropTrash();
            hasDroppedTrash = true;
        }
    }

    bool Reached(Vector3 target)
    {
        return Vector3.Distance(transform.position, target) < 0.2f;
    }

    void Serve()
    {
        MoneySystem.Instance.AddMoney(5);

        CustomerQueue.Instance.CustomerServed();

        willDropTrash = Random.value < 0.7f;
        hasDroppedTrash = false;
        dropDistance = Random.Range(1f, 5f);

        startMovePosition = transform.position;

        DecideNextAction();
    }

    void DecideNextAction()
    {
        float pollution = PollutionSystem.Instance.pollution;

        if (pollution < 50f && benchPoint != null && Random.value < 0.5f)
        {
            state = State.GoingToBench;
        }
        else
        {
            StartExit();
        }
    }

    void StartExit()
    {
        startMovePosition = transform.position;
        state = State.GoingToExit;
    }

    void DropTrash()
    {
        if (trashPrefab == null) return;

        Vector3 pos = transform.position + Vector3.up * 0.1f;

        Instantiate(trashPrefab, pos, Quaternion.identity);
    }
}