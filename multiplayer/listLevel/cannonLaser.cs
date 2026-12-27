using UnityEngine;
using Photon.Pun;
public class cannonLaser : MonoBehaviour
{
    public Transform spot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            CharacterController cc=other.GetComponent<CharacterController>();
            PhotonView photonView = other.GetComponent<PhotonView>();
            
            if (photonView != null && !photonView.IsMine)
            {
                // If we don't own this player over the network, ignore it 
                // (let the actual owner handle their own out-of-bounds trigger)
                return;
            }

            // 3. Safe Teleport Logic for Character Controller
            cc.enabled = false;
            other.transform.position = spot.position;
            cc.enabled = true;
        }
        
    }
}
