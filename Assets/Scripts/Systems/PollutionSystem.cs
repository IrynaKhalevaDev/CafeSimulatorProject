using UnityEngine;

public class PollutionSystem : MonoBehaviour
{
    public static PollutionSystem Instance;

    [Range(0, 100)]
    public float pollution = 0f;

    public bool waterStationActive = false;

    void Awake()
    {
        Instance = this;
    }

    public void AddPollution(float amount)
    {
        pollution += amount;
        pollution = Mathf.Clamp(pollution, 0f, 100f);

        Debug.Log("Pollution: " + pollution);
    }
}
