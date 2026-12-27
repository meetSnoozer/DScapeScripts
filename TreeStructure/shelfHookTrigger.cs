using UnityEngine;

public class shelfHookTrigger : MonoBehaviour
{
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
        Debug.Log(other.transform.name);
        if(other.transform.name.Contains("Cube")&& other.transform.parent.name.Contains("key chain"))
        {
            other.transform.parent.SetParent(transform);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if(other.transform.name.Contains("Cube")&& other.transform.parent.name.Contains("key chain"))
        {
            other.transform.parent.SetParent(null);
        }
    }
}
