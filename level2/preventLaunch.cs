using UnityEngine;

public class preventLaunch : MonoBehaviour
{
    Rigidbody rb;
    public float maxSpeed = 25f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
void FixedUpdate()
{
    

    if (rb.linearVelocity.magnitude > maxSpeed)
    {
        rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        
    }
}
    // Update is called once per frame
    void Update()
    {
        
    }
    void
     OnTriggerEnter(Collider other)
{
    
}
  void OnTriggerExit(Collider other)
{
    
}
}


