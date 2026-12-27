using UnityEngine;
using Photon.Pun;

public class slideParentTrigger : MonoBehaviourPun
{
    [Header("Trigger States")]
    public bool trigger1Active = false;
    public bool trigger2Active = false;

    [Header("References")]
    public slideManager mng;
    public slideManager mng2;
    public slideMovementScript slideMove,slide2;
    public slidePop popScript;
    public slidePush pushScript; // Make sure you have this reference assigned

    // Called by individual trigger scripts
    public void SetTrigger(int triggerID)
    {
        photonView.RPC("RPC_SyncTriggers", RpcTarget.All, triggerID);
    }

    [PunRPC]
    void RPC_SyncTriggers(int triggerID)
    {
        Debug.Log(triggerID);
        if (triggerID == 1) trigger1Active = true;
        if (triggerID == 2) trigger2Active = true;

        if (trigger1Active && trigger2Active)
        {
            ActivateBoth();
        }
    }

    void ActivateBoth()
    {
        Debug.Log("Both triggers are active!");
        
        // Enable movement with delay across all clients
        Invoke("delayedEnabler", 1f);
    }

    void delayedEnabler()
    {
        if (popScript != null) popScript.isActive = true;
        if (pushScript != null) pushScript.isActive = true;
        if (slideMove != null) slideMove.enabled = true;
        if (slide2 != null) slide2.enabled = true;
    }

    // Public method called when players want to pop slides via network RPC
    public void RequestPopSlides()
    {
        photonView.RPC("RPC_PopBothSlides", RpcTarget.All);
    }

    [PunRPC]
    void RPC_PopBothSlides()
    {
        if (mng != null) mng.popSlide();
        if (mng2 != null) mng2.popSlide();
    }
    public void RequestPushSlides()
{
    photonView.RPC("RPC_PushBothSlides", RpcTarget.All);
}

[PunRPC]
void RPC_PushBothSlides()
{
    if (mng != null) mng.pushSlide();
    if (mng2 != null) mng2.pushSlide();
}
}