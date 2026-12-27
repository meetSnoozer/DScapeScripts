using UnityEngine;

public class multiplayerReturn2LastSpawn : MonoBehaviour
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
        if (other.transform.name.Contains("Player"))
        {
            multiplayerMovementScript playerSc = other.transform.GetComponent<multiplayerMovementScript>();
            playerSc.returnPlayer();
        }
    }
}
