using UnityEngine;

public class blockSize : MonoBehaviour
{
    Rigidbody rb;
    bool onSlot = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        detectSlot();
    }
    void detectSlot()
    {
        RaycastHit hit;
        if(Physics.SphereCast(transform.position,transform.localScale.y/2,transform.forward,out hit, 50f))
        {
            if(hit.transform.name=="Combiner Slot")
            {
                rb=transform.gameObject.GetComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeAll;
            }
            else
        {
             rb=transform.gameObject.GetComponent<Rigidbody>();
            rb.constraints= RigidbodyConstraints.None;
        }
            
        }
        
    }
    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.name=="Combiner Slot")
        {
            onSlot = true;
            
        }
        if (collision.gameObject.name == transform.name&&onSlot)
        {
            Destroy(collision.gameObject);
            Vector3 currentScale = transform.localScale;
            
            transform.localScale = new Vector3(currentScale.x*2, currentScale.y*2,currentScale.z*2);
        }
        
    }
    void OnCollisionExit(Collision collision)
    {
        if(collision.gameObject.name=="Combiner Slot")
        {
            onSlot = false;
           
        }
        
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Arm")
        {
            rb = transform.GetComponent<Rigidbody>();
            rb.linearVelocity = new Vector3(30f,0,0);
        }
    }
}
