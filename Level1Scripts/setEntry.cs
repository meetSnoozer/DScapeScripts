using UnityEngine;
using System.Collections.Generic;
public class setEntry : MonoBehaviour
{
    List<string> seen = new List<string>();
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
        if (other.name != "Player")
        {
            if (seen.Contains(other.transform.name))
            {
                Destroy(other.gameObject);
                Debug.Log(seen[0]);
            }
            else
            {
                seen.Add(other.transform.name);
            }
        }
    }
    void OnTriggerExit(Collider other){
    if (other.name != "Player")
{
    for(int i = 0; i < seen.Count; i++)
            {
                if (seen[i] == other.name)
                {
                    seen.RemoveAt(i);
                    break;
                }
            }
}
}}
