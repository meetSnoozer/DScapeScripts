using UnityEngine;
using Photon.Pun;

public class multiplayerTreePlatform : MonoBehaviourPun
{
    public bool activated = false;
    bool gd = false;
    public multiplayerTreePlatform nextNode;

    void Start()
    {
        if (transform.name == "triggerDetect1")
        {
            activated = true;
            TurnGreen();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the local player triggered it to prevent duplicate RPC calls
        if (other.transform.tag == "Player" && activated)
        {
            PhotonView playerPv = other.transform.GetComponent<PhotonView>();
            
            // Optional: ensure only the local player's client triggers the network sync
            if (playerPv != null && playerPv.IsMine)
            {
                multiplayerMovementScript playerSc = other.transform.GetComponent<multiplayerMovementScript>();
                playerSc.isSafe = true;

                if (!gd)
                {
                    // Call the RPC so all clients activate the next node and turn it green
                    photonView.RPC("ActivateNextNodeRPC", RpcTarget.All);
                    gd = true;
                }
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.transform.tag == "Player")
        {
            PhotonView playerPv = other.transform.GetComponent<PhotonView>();
            if (playerPv != null && playerPv.IsMine)
            {
                multiplayerMovementScript playerSc = other.transform.GetComponent<multiplayerMovementScript>();
                playerSc.isSafe = false;
            }
        }
    }

    [PunRPC]
    void ActivateNextNodeRPC()
    {
        if (nextNode != null)
        {
            nextNode.activated = true;
            nextNode.TurnGreen();
        }
    }

    public void TurnGreen()
    {
        MeshRenderer parentRenderer = transform.parent.GetComponent<MeshRenderer>();
        if (parentRenderer != null)
        {
            parentRenderer.material.color = Color.green;
        }
    }
}