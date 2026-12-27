using UnityEngine;

public class multiplayerFinish : MonoBehaviour
{
    Level1Manager manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject mng = GameObject.Find("GameStateManager");
        manager = mng.GetComponent<Level1Manager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            manager.levelFinish();
        }
    }
}
