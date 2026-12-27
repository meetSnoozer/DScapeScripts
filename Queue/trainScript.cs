using UnityEngine;
using UnityEngine.Splines;
public class trainScript : MonoBehaviour
{
    GameObject manager;
    level3Tutorial tutorial;
    
    public SplineContainer splineContainer;
    playerMovement player;
    CharacterController controller;
    GameObject playerObject;
    public Transform slot;
    private float t = 0f;
    bool isMoving=false;
     Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerObject = GameObject.Find("Player");
        player = playerObject.GetComponent<playerMovement>();
        controller = playerObject.GetComponent<CharacterController>();
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeAll;
        manager = GameObject.Find("Manager");
        tutorial = manager.GetComponent<level3Tutorial>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        if (isMoving)
        {
            t += Time.deltaTime * 0.1f; 
        transform.position = splineContainer.EvaluatePosition(t);
        }
        
    }
    public void moveTrain()
    {
        isMoving=true;
        if (tutorial.arrowActive)
        {
            tutorial.closeArrow();
        }
        //rb.constraints = RigidbodyConstraints.FreezeRotation;
        //rb.AddForce(Vector3.forward*-70f,ForceMode.Impulse);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag.Contains("queueCart"))
        {
            ResetPosition();
        }
        if (collision.transform.tag == "Player")
        {
            if (playerObject.transform.parent==null)
            {
                controller.enabled = false;
                playerObject.transform.position = slot.transform.position;
                //controller.enabled=true;
                playerObject.transform.SetParent(transform);
                Debug.Log("chuchu");
            }

        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag.Contains("queueCart"))
        {
            ResetPosition();
        }
        if (other.transform.tag == "Player")
        {
            if (playerObject.transform.parent==null)
            {
                controller.enabled = false;
                playerObject.transform.position = slot.transform.position;
                //controller.enabled=true;
                playerObject.transform.SetParent(transform);
                Debug.Log("chuchu");
            }

        }
    }
    public void ResetPosition()
    {
        //t = 0f; // Reset progress to the start
        //transform.position = splineContainer.EvaluatePosition(0);
        isMoving=false;
        // If using Rigidbody, stop its momentum too!
        if (TryGetComponent<Rigidbody>(out var rb))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}
