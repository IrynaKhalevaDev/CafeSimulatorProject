using UnityEngine;

public class TrashBin : MonoBehaviour
{
    public Trash.TrashType acceptedType;

    private void OnTriggerEnter(Collider other)
    {
        Trash trash = other.GetComponent<Trash>();

        if (trash == null) return;

        if (trash.type == acceptedType)
        {
            PollutionSystem.Instance.AddPollution(-5f);

            Destroy(other.gameObject);
        }
        else
        {
            PollutionSystem.Instance.AddPollution(+5f);
            Destroy(other.gameObject);
        }
    }
}
