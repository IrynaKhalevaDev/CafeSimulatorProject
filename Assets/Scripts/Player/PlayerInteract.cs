using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public float interactDistance = 2f;
    public float interactRadius = 0.5f;
    public float interactHeight = 1.2f;
    public LayerMask interactLayer;

    private PlayerHold hold;

    void Start()
    {
        hold = GetComponent<PlayerHold>();
    }

    void Update()
    {
        Vector3 center = transform.position
                       + transform.forward * interactDistance
                       + Vector3.up * 0.5f;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (hold.heldObject != null) return;

            Collider[] hits = Physics.OverlapSphere(center, interactRadius, interactLayer);

            foreach (var hit in hits)
            {
                WaterStation station = hit.GetComponent<WaterStation>();
                if (station != null)
                {
                    station.TryActivate();
                    return;
                }

                if (hit.CompareTag("Pickup") || hit.CompareTag("OnTable"))
                {
                    hold.PickUp(hit.gameObject);
                    return;
                }
            }
        }

        if (Input.GetMouseButtonDown(1) && hold.heldObject != null)
        {
            hold.Drop();
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = transform.position
               + transform.forward * interactDistance
               + Vector3.up * 0.5f;

        Gizmos.DrawWireSphere(center, interactRadius);
    }
}
