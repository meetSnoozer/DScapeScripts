using UnityEngine;

public class multiplayerEndTrigger : MonoBehaviour
{
    public Transform newSpawn;
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.name.Contains("Player"))
        {
            other.transform.SetParent(null);
            multiplayerMovementScript playerSc = other.transform.GetComponent<multiplayerMovementScript>();
            playerSc.gravityMultiplier = 1.5f;
            playerSc.respawnSpot = newSpawn;
        }
    }
}
