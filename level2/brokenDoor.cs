using UnityEngine;

public class brokenDoor : MonoBehaviour
{
    bool done=false;
    public level1Tutorial tutorial;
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
            tutorial.brokenExit();
            Destroy(this.gameObject);
        }
    }
}
