using UnityEngine;

public class TreePollutionVisual : MonoBehaviour
{
    public GameObject aliveTree;
    public GameObject deadTree;

    private bool isDead = false;

    void Update()
    {
        float pollution = PollutionSystem.Instance.pollution;

        if (!isDead && pollution >= 50f)
        {
            aliveTree.SetActive(false);
            deadTree.SetActive(true);

            isDead = true;
        }
    }
}
