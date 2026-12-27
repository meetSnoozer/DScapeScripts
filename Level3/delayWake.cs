using UnityEngine;

public class delayWake : MonoBehaviour
{Collider collider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collider = GetComponent<Collider>();
        Invoke("wakeColl",1.5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void wakeColl()
    {
        collider.enabled=true;
    }
}
