using UnityEngine;

public class WaterStation : MonoBehaviour
{
    public int cost = 50;

    public Renderer stationRenderer;
    public Color inactiveColor = Color.gray;
    public Color activeColor = Color.cyan;

    private bool isActive = false;

    void Start()
    {
        UpdateVisual();
    }

    public void TryActivate()
    {
        if (isActive) return;

        if (MoneySystem.Instance.money >= cost)
        {
            MoneySystem.Instance.AddMoney(-cost);

            PollutionSystem.Instance.waterStationActive = true;
            isActive = true;

            ClearAllTrash();

            UpdateVisual();

            Debug.Log("Станция включена");
        }
        else
        {
            Debug.Log("Недостаточно денег");
        }
    }

    void ClearAllTrash()
    {
        Trash[] allTrash = FindObjectsByType<Trash>(FindObjectsSortMode.None);

        foreach (var trash in allTrash)
        {
            Destroy(trash.gameObject);
        }
    }

    void UpdateVisual()
    {
        if (stationRenderer != null)
        {
            stationRenderer.material.color = isActive ? activeColor : inactiveColor;
        }
    }
}
