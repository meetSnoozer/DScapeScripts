using UnityEngine;

public class bridgeTrigger : MonoBehaviour
{
    public GameObject support,bridge;
    public level1Tutorial tutorial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //support = GameObject.Find("suppoer");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.name == "Player")
        {
            Destroy(support);
            tutorial.collapse();
            Destroy(this.gameObject);
            
        }
    }
}
