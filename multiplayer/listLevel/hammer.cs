using UnityEngine;
using Photon.Pun;
public class hammer : MonoBehaviour
{ public Transform spawnPoint;
float rotationSpeed = 1.0f; // Time to complete one full swing (90 to -90 and back)
private Quaternion rot90, rotNeg90;

void Start()
{
    rot90 = Quaternion.Euler(0, 0, 90);
    rotNeg90 = Quaternion.Euler(0, 0, -90);
}

void Update()
{
    float pingPong = Mathf.PingPong(Time.time * rotationSpeed, 1.0f);
    transform.rotation = Quaternion.Slerp(rot90, rotNeg90, pingPong);
}
private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
        multiplayerMovementScript p1Script = other.GetComponent<multiplayerMovementScript>();
        p1Script.respawnSpot = spawnPoint;
        }
        
    }


    void RespawnPlayer(GameObject player)
    {
        CharacterController cc = player.GetComponent<CharacterController>();

        if (cc != null)
        {
            // IMPORTANT: You MUST disable the CharacterController to teleport
            cc.enabled = false;
            
            player.transform.position = spawnPoint.position;
            player.transform.rotation = spawnPoint.rotation;

            // Re-enable it so the player can move again
            cc.enabled = true;
        }
    }
}
