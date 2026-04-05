using UnityEngine;

public class TableZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pickup"))
        {
            other.tag = "OnTable";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("OnTable"))
        {
            other.tag = "Pickup";
        }
    }
}
