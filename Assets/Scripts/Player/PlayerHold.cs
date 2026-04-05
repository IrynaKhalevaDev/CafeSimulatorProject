using UnityEngine;
using static UnityEngine.UI.Image;

public class PlayerHold : MonoBehaviour
{
    public Transform holdPoint;
    public GameObject heldObject;

    void Update()
    {
        if (Input.GetMouseButtonDown(1) && heldObject != null)
        {
            Drop();
        }
    }

    public void PickUp(GameObject obj)
    {
        if (heldObject != null) return;

        heldObject = obj;

        obj.tag = "Pickup";

        obj.transform.SetParent(holdPoint);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = Quaternion.identity;

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
            rb.isKinematic = true;

        Collider col = obj.GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        BoxSpawner spawner = Object.FindFirstObjectByType<BoxSpawner>();
        if (spawner != null)
        {
            spawner.BoxTaken();
        }
    }

    public void Drop()
    {
        if (heldObject == null) return;

        Vector3 dropPosition;
        Vector3 forwardPoint = transform.position + transform.forward * 1f + Vector3.up * 0.5f;

        RaycastHit hit;
        if (Physics.Raycast(forwardPoint + Vector3.up * 2f, Vector3.down, out hit, 5f))
        {

            Collider itemCollider = heldObject.GetComponent<Collider>();

            if (itemCollider != null)
            {
                float height = itemCollider.bounds.extents.y;
                dropPosition = hit.point + Vector3.up * height;
            }
            else
            {
                dropPosition = hit.point;
            }
        }
        else
        {
            dropPosition = forwardPoint;
        }

        heldObject.transform.SetParent(null);
        heldObject.transform.position = dropPosition;
        heldObject.tag = "Pickup";

        Rigidbody rb = heldObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
        }

        Collider col = heldObject.GetComponent<Collider>();
        if (col != null)
            col.enabled = true;

        Collider[] hits = Physics.OverlapBox(
     heldObject.transform.position,
     heldObject.GetComponent<Collider>().bounds.extents
 );

        bool onTable = false;

        foreach (var h in hits)
        {
            if (h.GetComponent<TableZone>() != null)
            {
                onTable = true;
                break;
            }
        }

        heldObject.tag = onTable ? "OnTable" : "Pickup";

        heldObject = null;
    }
}
