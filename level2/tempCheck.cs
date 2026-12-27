using UnityEngine;

public class tempCheck : MonoBehaviour
{
    public string tempElement="";
    public bool iterationComplete=true;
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
        if (other.tag == "piston")
        {
            tempElement=other.name;
        }
        Debug.Log(tempElement);
    }
    void OnTriggerExit(Collider other)
    {
        if (other.tag == "piston")
        {
            tempElement="";
        }
        Debug.Log(tempElement);
    }
    
}
