using UnityEngine;

public class jumpNote : MonoBehaviour
{
    GameObject manager;
    level1Tutorial tutorial;
    bool isDone = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = GameObject.Find("GameStateManager");
        tutorial = manager.GetComponent<level1Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player"&&!isDone)
        {
            tutorial.shortBridge();
        }
    }
}
