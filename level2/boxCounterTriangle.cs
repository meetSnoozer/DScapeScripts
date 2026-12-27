using UnityEngine;
using System.Collections.Generic;
public class boxCounterTriangle : MonoBehaviour
{
    List<GameObject> pyraList = new List<GameObject>();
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
        if (other.tag == "pyra")
        {
            pyraList.Add(other.gameObject);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.tag == "pyra")
        {
            pyraList.Remove(other.gameObject);
        }
    }
    public int getCount()
    {
        return pyraList.Count;
    }
    
}
