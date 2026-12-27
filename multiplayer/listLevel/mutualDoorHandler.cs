using UnityEngine;
using Photon.Pun;

public class mutualDoorHandler : MonoBehaviourPun
{
    public int btnCounter = 0;
    public mutualButtonSc door1;
    public mutualButtonSc door2;

    // Called by buttons; allows any client to request the counter to go up
    public void RequestAddCounter()
    {
        // Send an RPC to everyone so that the increment happens reliably on all clients
        photonView.RPC("RPC_IncrementCounter", RpcTarget.All);
    }

    [PunRPC]
    void RPC_IncrementCounter()
    {
        // Prevent double-counting if an RPC arrives late or out-of-order
        // (Optional safety measure: ensure we don't count past 2)
        if (btnCounter < 2)
        {
            btnCounter++;

            if (btnCounter >= 2)
            {
                if (door1 != null) door1.opend1();
                if (door2 != null) door2.opend1();
            }
        }
    }
}