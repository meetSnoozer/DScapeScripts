using UnityEngine;
using Photon.Pun;

public class slidePush : MonoBehaviourPun
{
    public slideManager mng, mng2;
    public slideParentTrigger parentTrigger;
    public slideMovementScript slideMove;
    public bool isActive = false;
    bool done = false,safetyPin=false;
    Transform playerTransform;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        // Ensure we only process for the local player
        PhotonView targetView = other.GetComponent<PhotonView>();
        if (targetView != null && !targetView.IsMine) return;

        // 1. When active and player enters again
        if (isActive)
        {
            if (!safetyPin)
            {
                safetyPin=true;
                return;
            }
            // Request parent trigger to push slides across the network via RPC
            if (parentTrigger != null)
            {
                parentTrigger.RequestPushSlides();
            }
        }
        
        // 2. When first entering the trigger (not yet active)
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
        parentTrigger.SetTrigger(2);
    }

            //isActive=true;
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