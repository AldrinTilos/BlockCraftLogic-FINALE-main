using UnityEngine;
using UnityEngine.InputSystem;

public class VRBlockDestroyer : MonoBehaviour
{
    public InputActionProperty destroyAction;

    public float rayDistance = 20f;

    public LayerMask blockLayer;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.red);

        if (destroyAction.action.WasPressedThisFrame())
        {
            if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, blockLayer))
            {
                Destroy(hit.collider.gameObject);
            }
        }
    }
}