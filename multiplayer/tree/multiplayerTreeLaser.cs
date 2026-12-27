using UnityEngine;
using Photon.Pun;
public class multiplayerTreeLaser : MonoBehaviour
{
    Transform respawnSpot;
    float speed = 5f;
    void Start(){
        GameObject resObj = GameObject.Find("respawnSpot");
        respawnSpot = resObj.transform;
        string dif = PlayerPrefs.GetString("dif","");
        
        switch (dif)
        {
            case "Easy":
                speed = 4f;
                break;
            case "Normal":
                speed = 5f;
                break;
            case "Hard":
                speed = 7f;
                break;
            case "Impossible":
                speed = 13f;
                break;
            default:
                Debug.Log("Can't find dif value");
                break;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void FixedUpdate(){
         // Adjust speed as needed
        transform.parent.position = transform.parent.position + new Vector3(0f, 0f, -speed * Time.fixedDeltaTime);
    }
    void OnTriggerEnter(Collider other){
        if(other.transform.tag=="Player"){
            multiplayerMovementScript playersc = other.gameObject.GetComponent<multiplayerMovementScript>();
            if(!playersc.isSafe){
                Debug.Log("kill");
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
            other.transform.position = respawnSpot.position;
            cc.enabled = true;
        }
        else
        {
            // Fallback for non-character objects
            PhotonView photonView = other.GetComponent<PhotonView>();
            if (photonView == null || photonView.IsMine)
            {
                other.transform.position = respawnSpot.position;
            }
        }
            }
            
        }
        if(other.transform.name=="despawn"){
            Destroy(transform.parent.gameObject);
        }
    }
}
