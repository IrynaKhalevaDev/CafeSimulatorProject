using UnityEngine;

public class GroundPollutionVisual : MonoBehaviour
{
    public Renderer groundRenderer;

    public Color cleanColor = new Color(0.2f, 0.5f, 0.2f); 
    public Color dirtyColor = new Color(0.3f, 0.1f, 0.3f);  

    void Update()
    {
        float pollution = PollutionSystem.Instance.pollution;

        if (pollution >= 75f)
        {
            groundRenderer.material.color = dirtyColor;
        }
        else
        {
            groundRenderer.material.color = cleanColor;
        }
    }
}
