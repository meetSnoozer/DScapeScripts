using UnityEngine;
using System.Collections.Generic;
public class boxCounter : MonoBehaviour
{
   List<GameObject> spheres = new List<GameObject>();


    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "circle")
        {
            spheres.Add(other.gameObject);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.tag == "circle")
        {
            spheres.Remove(other.gameObject);
        }
    }
    public int getCount()
    {
        return spheres.Count;
    }
}
