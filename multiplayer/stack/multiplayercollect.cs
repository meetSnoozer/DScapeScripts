
using UnityEngine;
using Photon.Pun; // Don't forget to include Photon.Pun

public class multiplayercollect : MonoBehaviourPun
{
    public multiplayerStackPlatforms stacksc;

    void OnTriggerEnter(Collider other)
    {
        // 1. Check if the object entering is tagged as "Player"
        if (other.CompareTag("Player"))
        {
            // 2. Get the PhotonView of the player that entered the trigger
            PhotonView targetPhotonView = other.GetComponent<PhotonView>();

            // 3. Make sure it has a PhotonView and that it is the LOCAL player's avatar
            if (targetPhotonView != null && targetPhotonView.IsMine)
            {
                // Call the RPC so all players execute the collection logic
                photonView.RPC("CollectItemRPC", RpcTarget.All);
            }
        }
    }

    [PunRPC]
    void CollectItemRPC()
    {
        // Ensure this block only runs if 'stacksc' is assigned safely
        if (stacksc != null)
        {
            stacksc.updateDisplay();
        }

        // Destroy the collectible object across all clients
        Destroy(this.gameObject);
    }
}