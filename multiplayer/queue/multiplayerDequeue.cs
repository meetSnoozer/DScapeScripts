using UnityEngine;
using Photon.Pun;
public class multiplayerDequeue : MonoBehaviourPun
{
    public Transform tube,releaseSlot;
    public void dequeue()
    {
        // Broadcast the dequeue action to all players in the room
        if (photonView != null)
        {
            photonView.RPC("ExecuteDequeue", RpcTarget.AllBuffered);
        }
        else
        {
            ExecuteDequeue(); // Fallback for offline testing
        }
    }

    [PunRPC]
    void ExecuteDequeue()
    {
        if (tube.childCount > 2)
        {
            Transform lastChild = tube.GetChild(tube.childCount - 1);
            
            // Move and unparent
            lastChild.position = releaseSlot.position;
            lastChild.SetParent(null);

            // Enable gravity
            Rigidbody rb = lastChild.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.useGravity = true;
            }
        }
        
        rearrangeChildren();
    }

    void rearrangeChildren()
    {
        Transform current;
        for (int i = 0; i < tube.childCount; i++)
        {
            current = tube.GetChild(tube.childCount - i - 1);
            current.localPosition = new Vector3(0f, .8f - (.4f * i), 0f);
        }
    }
    
    /*
    public void dequeue()
    {
        if (tube.childCount > 2)
        {
            Transform lastChild = tube.GetChild(tube.childCount-1);
            lastChild.position = releaseSlot.position;
            lastChild.SetParent(null);
            Rigidbody rb = lastChild.GetComponent<Rigidbody>();
            rb.useGravity = true;
        }
        rearrangeChildren();
    }
    void rearrangeChildren()
    {
        Transform current;
        for(int i = 0; i < tube.childCount; i++)
        {
            current = tube.GetChild(tube.childCount-i-1);
            current.localPosition = new Vector3(0f,.8f-(.4f*i),0f);
        }
    }
    */
}
