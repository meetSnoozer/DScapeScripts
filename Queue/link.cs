using UnityEngine;

public class link : MonoBehaviour
{
    public bool connected=true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void EditLink()
    {
        connected=!connected;
    }
}
