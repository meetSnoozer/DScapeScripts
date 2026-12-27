using UnityEngine;

public class intPlatform : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
     void OnCollisionEnter(Collision other)
    {
        if (!other.transform.name.Contains("intBall"))
        {
            Rigidbody rb = other.gameObject.GetComponent<Rigidbody>();
            Vector3 launchDirection = (Vector3.up + Vector3.right).normalized;
            //rb.AddForce(launchDirection * 5f, ForceMode.Impulse);
            //rb.AddForce(Vector3.up*15, ForceMode.Impulse);
            //rb.linearVelocity = launchDirection * 5f;
            rb.linearVelocity = new Vector3(4,11,0);
        }
        else
        {
            Rigidbody rb = other.gameObject.GetComponent<Rigidbody>();
            //Vector3 launchDirection = (Vector3.up + Vector3.right).normalized;
            //rb.AddForce(launchDirection * 5f, ForceMode.Impulse);
            //rb.AddForce(Vector3.up*15, ForceMode.Impulse);
            //rb.linearVelocity = launchDirection * 5f;
            rb.linearVelocity = new Vector3(5,0,0);
        }
    }
}
