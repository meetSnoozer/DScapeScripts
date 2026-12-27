


using UnityEngine;
using Photon.Pun;
public class multiplayerHanoiBlock : MonoBehaviourPun
{
    private Rigidbody rb;
    private PhotonTransformView ptv;
    bool grabbed=false,stacked=false;
    void Awake(){
        rb = GetComponent<Rigidbody>();
        ptv = GetComponent<PhotonTransformView>();
    } 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.isKinematic=false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.name == "Cube")
        {
            stacked=true;
        rb.isKinematic=true;
        }
        /*
        // 1. Am I the one being moved?
        if (photonView.IsMine)
        {
            // 2. Did I hit a "Sensor" on top of another disk?
            if (other.transform.name=="Cube")
            {
                // 3. Find the PhotonView of the disk BELOW me
                PhotonView diskBelow = other.GetComponentInParent<PhotonView>();

                if (diskBelow != null)
                {
                    // 4. Tell the disk below to freeze
                    diskBelow.RPC("RPC_FreezeThisObject", RpcTarget.AllBuffered);
                }
            }
        }
        */
    }

    private void OnTriggerExit(Collider other)
    {
         if (other.transform.name == "Cube")
        {
            stacked =false;
        }
        
    }
    private void OnTriggerStay(Collider other)
    {
         if (other.transform.name == "Cube")
        {
            stacked =true;
            rb.isKinematic=true;
        }
        
    }
    public void SetNetworkSync(bool active)
    {
        if(stacked){return;}
            if (ptv != null) ptv.enabled = active;
        rb.isKinematic=false;
        
        //if (rb != null) rb.isKinematic = !active; // Physics off when not held or snapped
    }
     
/*
 [PunRPC]
    public void RPC_FreezeThisObject()
    {
        if (rb != null)
        {
            rb.isKinematic = true; 
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
        if (ptv != null) 
    {
        ptv.enabled = false;
    }
    }

    [PunRPC]
    public void RPC_UnFreezeThisObject()
    {
        if (rb != null)
        {
            rb.isKinematic = false; 
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
        if (ptv != null) 
    {
        ptv.enabled = true;
    }
    }
*/
   
}

