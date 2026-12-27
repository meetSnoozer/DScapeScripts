using UnityEngine;

public class choosePath : MonoBehaviour
{
    GameObject manager;
    level2Tutorial tutorial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = GameObject.Find("Manager");
        tutorial = manager.GetComponent<level2Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            tutorial.choosePath();
            Destroy(gameObject);
        }
    }
}
