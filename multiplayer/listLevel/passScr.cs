using UnityEngine;

public class passScr : MonoBehaviour
{
    public Transform receiver;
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
        other.transform.position=receiver.position;
    }
}
