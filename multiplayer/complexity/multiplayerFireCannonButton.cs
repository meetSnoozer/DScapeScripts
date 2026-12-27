using UnityEngine;
using Photon.Pun; // Required for PUN 2

public class multiplayerFireCannonButton : MonoBehaviourPun
{
    public multiplayerCannon cannon;

    // Call this method from your UI Button OnClick() event
    public void fireCommand()
    {
        // Send an RPC so this action executes on all clients (players) in the room
        photonView.RPC("RPC_FireCannon", RpcTarget.All);
    }

    [PunRPC]
    void RPC_FireCannon()
    {
        if (cannon != null)
        {
            cannon.ButtonFire(transform.parent.name);
        }
    }
}