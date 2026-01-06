using UnityEngine;

public class DTBlock : MonoBehaviour
{
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = transform.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Arm")
        {
            //rb = transform.GetComponent<Rigidbody>();
            rb.linearVelocity = new Vector3(30f,0,0);
        }
    }
}
