using UnityEngine;

public class point2exit : MonoBehaviour
{
    GameObject manager;
    level3Tutorial tutorial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = GameObject.Find("Manager");
        tutorial = manager.GetComponent<level3Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Player")
        {
            tutorial.viewExit2();
        Destroy(gameObject);
        }

    }
}
