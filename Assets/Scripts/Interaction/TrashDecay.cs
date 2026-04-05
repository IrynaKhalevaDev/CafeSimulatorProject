using UnityEngine;

public class TrashDecay : MonoBehaviour
{
    public float lifetime = 5f; 
    public float pollutionAmount = 5f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= lifetime)
        {
            Decay();
        }
    }

    void Decay()
    {
        PollutionSystem.Instance.AddPollution(pollutionAmount);
        Destroy(gameObject);
    }
}
