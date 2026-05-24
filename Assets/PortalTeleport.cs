using UnityEngine;

public class PortalTeleport : MonoBehaviour
{
    public Transform destination;
    public Transform playerRig;

    private bool canTeleport = true;

    private CharacterController cc;

    private void Start()
    {
        cc = playerRig.GetComponent<CharacterController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canTeleport) return;

        if (other.CompareTag("Player"))
        {
            StartCoroutine(Teleport());
        }
    }

    private System.Collections.IEnumerator Teleport()
    {
        canTeleport = false;

        if (cc != null)
            cc.enabled = false;

        playerRig.SetPositionAndRotation(
            destination.position,
            destination.rotation
        );

        yield return null;

        if (cc != null)
            cc.enabled = true;

        yield return new WaitForSeconds(1f);

        canTeleport = true;
    }
}