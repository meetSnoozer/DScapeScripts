using UnityEngine;

public class basketScript : MonoBehaviour
{
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb= GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.transform.name.Contains("slot"))
        {
            transform.SetParent(other.transform);
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
    }
    void OnCollisionExit(Collision other)
    {
        if (other.transform.name.Contains("slot"))
        {
            transform.SetParent(null);
        }
    }
}
