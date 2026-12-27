using UnityEngine;

public class changePlayerSpawn : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Player")
        {
            multiplayerMovementScript playerSc = other.gameObject.GetComponent<multiplayerMovementScript>();
            playerSc.respawnSpot = transform.GetChild(0);
            Destroy(this.gameObject);
        }
    }
}
