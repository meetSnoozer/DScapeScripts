using UnityEngine;
using Photon.Pun;

public class KillZone : MonoBehaviour
{
    // Drag your spawn point transform here in the inspector
    public Transform spawnPoint; 

    private void OnTriggerEnter(Collider other)
    {
        // 1. Check if the object has a PhotonView
        PhotonView pv = other.GetComponent<PhotonView>();

        // 2. Only run the logic if it's OUR player (LocalPlayer)
        if (pv != null && pv.IsMine)
        {
            RespawnPlayer(other.gameObject);
        }
    }

    void RespawnPlayer(GameObject player)
    {
        CharacterController cc = player.GetComponent<CharacterController>();

        if (cc != null)
        {
            // IMPORTANT: You MUST disable the CharacterController to teleport
            cc.enabled = false;
            
            player.transform.position = spawnPoint.position;
            player.transform.rotation = spawnPoint.rotation;

            // Re-enable it so the player can move again
            cc.enabled = true;
        }
    }
}