using UnityEngine;
using Photon.Pun;

public class MultiplayerOutOfBounds : MonoBehaviour
{
    public Transform respawnSpot;

    void OnTriggerEnter(Collider other)
    {
        // 1. Check if it has a Character Controller
        if (other.TryGetComponent<CharacterController>(out CharacterController cc))
        {
            // 2. Check if it has a PhotonView and if this client owns this specific character
            PhotonView photonView = other.GetComponent<PhotonView>();
            
            if (photonView != null && !photonView.IsMine)
            {
                // If we don't own this player over the network, ignore it 
                // (let the actual owner handle their own out-of-bounds trigger)
                return;
            }

            // 3. Safe Teleport Logic for Character Controller
            cc.enabled = false;
            other.transform.position = respawnSpot.position;
            cc.enabled = true;
        }
        else
        {
            // Fallback for non-character objects
            PhotonView photonView = other.GetComponent<PhotonView>();
            if (photonView == null || photonView.IsMine)
            {
                other.transform.position = respawnSpot.position;
            }
        }
    }
}