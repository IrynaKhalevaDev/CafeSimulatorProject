using UnityEngine;
using TMPro;

public class PollutionUI : MonoBehaviour
{
    public TextMeshProUGUI pollutionText;

    void Update()
    {
        float pollution = PollutionSystem.Instance.pollution;
        pollutionText.text = "Загрязнение: " + Mathf.RoundToInt(pollution) + "%";
    }
}
