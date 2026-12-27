using UnityEngine;

public class multiplayerCompButtonSpace : MonoBehaviour
{
    public Rigidbody rb;
    public Transform obj;
    private Vector3 origin;

    void Start()
    {
        if (obj != null)
        {
            origin = obj.position;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Triggers when the player steps onto the area
        if (other.CompareTag("Player"))
        {
            rb.useGravity = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Triggers when the player leaves the area
        if (other.CompareTag("Player"))
        {
            rb.useGravity = false;
            obj.position = origin;
            
            // Optional: Reset momentum so it doesn't keep falling instantly when re-triggered
            rb.linearVelocity = Vector3.zero; 
            rb.angularVelocity = Vector3.zero;
        }
    }
}