using UnityEngine;
using Photon.Pun;

public class slidePop : MonoBehaviourPun
{
    public slideManager mng, mng2;
    public slideParentTrigger parentTrigger;
    public slideMovementScript slideMove;
    public bool isActive = false; 
    bool done = false;
    Transform playerTransform;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PhotonView targetView = other.GetComponent<PhotonView>();
        if (targetView != null && !targetView.IsMine) return; // Only process for local player

        // 1. When active and player enters again
        if (isActive)
        {
            // Tell the parent trigger manager to handle popping both slides across the network
            if (parentTrigger != null)
            {
                parentTrigger.RequestPopSlides();
            }
        }
        
        // 2. When first entering the trigger
        if (!isActive)
        {
           
            /*
            other.transform.SetParent(transform);
            
            multiplayerMovementScript sc = other.gameObject.GetComponent<multiplayerMovementScript>();
            if (sc != null)
            {
                sc.controller.enabled = false;
                sc.gravityMultiplier = 2f;
            }
            
            if (mng != null) mng.playerPos = other.transform;
            playerTransform = other.transform;
            // Tell the parent trigger manager that this trigger has been hit (ID 2 for push)
            if (parentTrigger != null)
            {
                parentTrigger.SetTrigger(2);
            }
            */
            if (targetView != null)
    {
        targetView.RPC("RPC_AttachToTrigger", RpcTarget.All, photonView.ViewID);
    }

    if (mng != null) mng.playerPos = other.transform;
    playerTransform = other.transform;

    if (parentTrigger != null)
    {
        parentTrigger.SetTrigger(1);
    }
        }

        // 3. Reaching the security drawer
        if (other.transform.CompareTag("securityDrawer") && !done)
        {
            if (slideMove != null) slideMove.enabled = false;
            Invoke("delayedFree", 1f);
        }
    }

    void delayedFree()
    {
        if (playerTransform != null)
        {
            playerTransform.SetParent(null);
            done = true;
        }
    }
}