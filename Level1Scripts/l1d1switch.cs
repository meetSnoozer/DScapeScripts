using UnityEngine;

public class l1d1switch : MonoBehaviour
{
    public Level1Manager manager;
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
        if (other.tag == "Finish")
        {
            manager.unlockDoor(0);
        }
    }
}
