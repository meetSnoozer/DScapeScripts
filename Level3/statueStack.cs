using UnityEngine;

public class statueStack : MonoBehaviour
{
    bool moveable=true;
    private Quaternion _initialRotation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _initialRotation = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        checkObjectUp();
        transform.rotation = _initialRotation;
    }
    void checkObjectUp()
    {

        Vector3 p1 = transform.position + new Vector3(.8f,0,0);
        Vector3 p2 = transform.position + new Vector3(-.8f,0,0);
        Vector3 p3 = transform.position + new Vector3(0,0,.8f);
        Vector3 p4 = transform.position + new Vector3(0,0,-.8f);
        RaycastHit hit;
        if(Physics.Raycast(transform.position,transform.up,out hit, 1f))
        {
            Destroy(transform.GetComponent<Rigidbody>());
            moveable=false;
            //Debug.Log("hit");
        }
        else if (Physics.Raycast(p1,transform.up,out hit, 1f))
        {
            Destroy(transform.GetComponent<Rigidbody>());
        }
        else if (Physics.Raycast(p2,transform.up,out hit, 1f))
        {
            Destroy(transform.GetComponent<Rigidbody>());
        }
        else if (Physics.Raycast(p3,transform.up,out hit, 1f))
        {
            Destroy(transform.GetComponent<Rigidbody>());
        }
        else if (Physics.Raycast(p4,transform.up,out hit, 1f))
        {
            Destroy(transform.GetComponent<Rigidbody>());
        }
        else
        {
            if (gameObject.GetComponent<Rigidbody>()==null)
            {
                transform.gameObject.AddComponent<Rigidbody>();
            }
            
        }
    }
}
