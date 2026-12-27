using UnityEngine;
using Photon.Pun;

public class queueTransport : MonoBehaviourPun // 1. Changed to MonoBehaviourPun
{
    void OnTriggerEnter(Collider other)
    {
        // 2. ONLY the Master Client should detect the collision to prevent duplicate commands
        if (!PhotonNetwork.IsMasterClient) return;

        if (other.transform.name.Contains("Sphere"))
        {
            PhotonView sphereView = other.GetComponent<PhotonView>();
            
            if (sphereView != null)
            {
                // Optional: Master client takes ownership of the queue item
                if (!sphereView.IsMine)
                {
                    sphereView.RequestOwnership();
                }

                // 3. Send an RPC to all players, passing the Sphere's unique Network ID
                photonView.RPC("CatchSphereRPC", RpcTarget.AllBuffered, sphereView.ViewID);
            }
        }
    }

    [PunRPC]
    void CatchSphereRPC(int sphereViewID)
    {
        // 4. Find the specific sphere using the ID we passed
        PhotonView sphereView = PhotonView.Find(sphereViewID);
        if (sphereView == null) return;

        Transform sphereTransform = sphereView.transform;

        // Parent it
        sphereTransform.SetParent(transform, true);

        // Stop Physics
        Rigidbody rb = sphereTransform.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero; // Good to stop rotation too!
        }

        // Disable network physics syncing so it sits quietly in the tube
        PhotonRigidbodyView rbView = sphereTransform.GetComponent<PhotonRigidbodyView>();
        if (rbView != null)
        {
            rbView.enabled = false;
        }

        rearrangeChildren();
    }

    void rearrangeChildren()
    {
        Transform current;
        for (int i = 0; i < transform.childCount; i++)
        {
            current = transform.GetChild(i);
            current.localPosition = new Vector3(0f, .8f - (.4f * i), 0f);
        }
    }
}