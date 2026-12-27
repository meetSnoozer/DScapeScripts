using UnityEngine;
using System.Collections.Generic;
public class boxCounterCube : MonoBehaviour
{
   List<GameObject> cubes = new List<GameObject>();


    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "cube")
        {
            cubes.Add(other.gameObject);
            //Collider collider = other.gameObject.GetComponent<Collider>();
            //rb.isKinematic=true;
            other.gameObject.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.tag == "cube")
        {
            cubes.Remove(other.gameObject);
        }
    }
    public int getCount()
    {
        return cubes.Count;
    }
}
