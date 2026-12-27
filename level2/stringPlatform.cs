using UnityEngine;

public class stringPlatform : MonoBehaviour
{
    void OnCollisionEnter(Collision other)
    {
        if (!other.transform.name.Contains("stringBall"))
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
            if(transform.name=="boolPlatform (10)")
            {
                rb.linearVelocity = new Vector3(20,0,0);
            }
            else
            {
                rb.linearVelocity = new Vector3(5,0,0);
            }
            
        }
    }
}
