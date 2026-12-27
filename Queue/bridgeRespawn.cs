using UnityEngine;

public class bridgeRespawn : MonoBehaviour
{
    public GameObject player,spawn;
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
        if (other.tag == "Player")
        {
            CharacterController controller = player.GetComponent<CharacterController>();
            controller.enabled=false;
            player.transform.position = spawn.transform.position;
            controller.enabled=true;
        }
    }
}
