using UnityEngine;
using Photon.Pun; // Include PUN namespace

public class multiplayerTreeBSTNode : MonoBehaviourPun // Inherit from MonoBehaviourPun
{
    private bool isActive = false;
    
    [Tooltip("Color index mapping: 0=Yellow, 1=Red, 2=Green, 3=Blue, 4=Purple, 5=White")]
    public int val = 0;

    void Update()
    {
        // Only respond to key inputs if this node is active AND it belongs to the local player (or you allow shared control)
        if (!isActive) return;

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            // Request color adjustment across the network
            photonView.RPC("RPC_AdjustNodeColor", RpcTarget.All, -1);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            photonView.RPC("RPC_AdjustNodeColor", RpcTarget.All, 1);
        }
    }

    [PunRPC]
    void RPC_AdjustNodeColor(int step)
    {
        // Update and wrap 'val' between 0 and 5 globally
        val += step;
        if (val < 0)
        {
            val = 5;
        }
        else
        {
            val = val % 6;
        }

        // Update visuals
        if (transform.childCount > 0)
        {
            Transform selection = transform.GetChild(0);

            foreach (Transform child in selection)
            {
                child.gameObject.SetActive(false);
            }

            if (val < selection.childCount)
            {
                selection.GetChild(val).gameObject.SetActive(true);
            }
        }

        // Only let the Master Client (or the person who made the change) check the nodes to avoid duplicate triggers
        if (PhotonNetwork.IsMasterClient)
        {
            multiplayerBSTHandle parentSc = GetComponentInParent<multiplayerBSTHandle>();
            if (parentSc != null)
            {
                parentSc.checkNodes();
            }
        }
    }

    public void deactivateNode()
    {
        isActive = false;
        if (transform.childCount > 1)
        {
            transform.GetChild(1).gameObject.SetActive(false);
        }
    }

    public void activateNode()
    {
        multiplayerBSTHandle parentSc = GetComponentInParent<multiplayerBSTHandle>();
        if (parentSc != null)
        {
            parentSc.resetNodeStatus();
        }

        isActive = true;

        if (transform.childCount > 1)
        {
            transform.GetChild(1).gameObject.SetActive(true);
        }
    }
}