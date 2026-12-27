using UnityEngine;

public class camPoke : MonoBehaviour
{
    Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       cam = GetComponent<Camera>();
    cam.enabled = false;
    cam.enabled = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
}
