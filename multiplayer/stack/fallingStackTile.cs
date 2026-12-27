using UnityEngine;
using Photon.Pun;
public class fallingStackTile : MonoBehaviour
{
    Transform respo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject tempObjec = GameObject.Find("lastSpawn");
        respo = tempObjec.transform;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other){
        if(other.transform.name=="despawner"){
            Destroy(this.gameObject);
        }
        if(other.transform.tag=="Player"){
            if (other.TryGetComponent<CharacterController>(out CharacterController cc))
        {
            // 2. Check if it has a PhotonView and if this client owns this specific character
            PhotonView photonView = other.GetComponent<PhotonView>();
            
            if (photonView != null && !photonView.IsMine)
            {
                // If we don't own this player over the network, ignore it 
                // (let the actual owner handle their own out-of-bounds trigger)
                return;
            }

            // 3. Safe Teleport Logic for Character Controller
            cc.enabled = false;
            other.transform.position = respo.position;
            cc.enabled = true;
        }
        else
        {
            // Fallback for non-character objects
            PhotonView photonView = other.GetComponent<PhotonView>();
            if (photonView == null || photonView.IsMine)
            {
                other.transform.position = respo.position;
            }
        }
        }
    }
}
