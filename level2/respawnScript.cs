using UnityEngine;

public class respawnScript : MonoBehaviour
{
    public Transform respawn;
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
            CharacterController controller = other.gameObject.GetComponent<CharacterController>();
            controller.enabled=false;
            other.transform.position = respawn.position;
            controller.enabled=true;
        }
        if (other.tag == "mergeBox")
        {
            other.transform.position = respawn.position;
        }
    }
}
