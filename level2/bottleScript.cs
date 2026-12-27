using UnityEngine;

public class bottleScript : MonoBehaviour
{
    Rigidbody rb;
    Vector3 pos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        pos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
        transform.rotation = new Quaternion(0,0,0,0);
        if (transform.GetComponent<Rigidbody>() == null)
        {
            transform.position=pos;
        }
    }
}
