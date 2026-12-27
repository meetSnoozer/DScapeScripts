using UnityEngine;
using System.Collections.Generic;
public class conveyorHandle : MonoBehaviour
{
    List<GameObject> blocks = new List<GameObject>();
    public conveyorSpawn spawner;
    public bool clean = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        blocks.RemoveAll(item => item == null);
        if (blocks.Count == 0)
        {
            clean=true;
        }
        if (blocks.Count > 0)
        {
            clean=false;
        }
    }
    public void moveObjects()
    {
        spawner.canSpawn=true;
        foreach(GameObject child in blocks)
        {
            if (child != null)
            {
                
            Rigidbody rb = child.GetComponent<Rigidbody>();
            
                if (rb != null)
                {
                    rb.constraints = RigidbodyConstraints.None;
                }
            }
        }
    }
    public void stopMove()
    {
        spawner.canSpawn=false;
        foreach(GameObject child in blocks)
        {
            Rigidbody rb = child.GetComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "cube")
        {
            blocks.Add(other.gameObject);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.tag == "cube")
        {
            blocks.Remove(other.gameObject);
        }
    }
}
