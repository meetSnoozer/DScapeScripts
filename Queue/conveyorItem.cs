using UnityEngine;

public class conveyorItem : MonoBehaviour
{
    Rigidbody rb;
    bool hit = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.parent != null)
        {
            transform.position = Vector3.MoveTowards(
            transform.position, 
            transform.parent.position, 
            15f * Time.deltaTime
        );
        }
        if (!hit)
        {
            rb.linearVelocity=Vector3.forward*10f;
        }
        
    }
    void OnCollisionEnter(Collision other)
    {
        //Debug.Log(other.transform.name);
        if (other.transform.name == "Conveyor"&&!hit)
        {

            rb.linearVelocity=Vector3.forward*10f;

        }
        
    }
    
    void OnCollisionStay(Collision other)
    {
        if (other.transform.name == "Conveyor"&&!hit)
        {

            rb.linearVelocity=Vector3.forward*10f;
        }

    }
    void OnTriggerEnter(Collider other)
    {
        if (other.name == "checker")
        {
            hit=true;
        }
        if (other.tag == "wall")
        {
            Destroy(this.gameObject);
        }
    }
}
