using UnityEngine;

public class queueReset : MonoBehaviour
{
    public queueSpawner q1,q2,q3;
    public conveyorSpawn blockSpawner;
    public conveyorHandle handle;
    public checkItem checkScript;
    public GameObject indicators1,indicators2,indicators3,checker,main1,main2,main3;
    public Transform slots;
    public level3Tutorial tutorial;
    Collider col;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        col = checker.gameObject.GetComponent<Collider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void resetQueue()
    {
        q1.updateDisplay();
        q2.updateDisplay();
        q3.updateDisplay();
        blockSpawner.index=0;
        
        GameObject[] blocks = GameObject.FindGameObjectsWithTag("cube");
        GameObject[] goodContainers = GameObject.FindGameObjectsWithTag("chargedKey");
        foreach(GameObject blk in blocks)
        {
            blk.SetActive(false);
        }
        /*
       
        */
        foreach(GameObject blk in goodContainers)
        {
            Destroy(blk);
        }
        blockSpawner.canSpawn=true;
        handle.moveObjects();
        main1.SetActive(true);
        main2.SetActive(true);
        main3.SetActive(true);
        foreach(Transform slot in slots)
        {
            if (slot.childCount == 1)
            {
                slot.GetChild(0).gameObject.SetActive(false);
                slot.GetChild(0).SetParent(null);
                //Destroy(slot.GetChild(0).gameObject);
            }
        }
        checkScript.match=true;
        col.enabled=false;
        Invoke("resetCollider",1f);
        foreach(Transform child in indicators1.transform)
        {
            child.gameObject.SetActive(true);
        }
        foreach(Transform child in indicators2.transform)
        {
            child.gameObject.SetActive(true);
        }
        foreach(Transform child in indicators3.transform)
        {
            child.gameObject.SetActive(true);
        }
        tutorial.currentProgres = 0f;
        tutorial.percentProgress = 0f;
    }
    void resetCollider()
    {
        col.enabled = true;
    }
}
