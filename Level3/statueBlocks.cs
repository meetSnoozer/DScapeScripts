using UnityEngine;
using UnityEngine.UI;
public class statueBlocks : MonoBehaviour
{Vector3 cords,previous;
    public string holderName,temp;
    public bool onHold=false;
    public GameObject firstStand;
    Quaternion rotationOrigin;
    Rigidbody rb;
    Text errorTxt;
    GameObject effects,errorObject,error;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     void Start()
    {
        rotationOrigin = transform.rotation;
        cords=firstStand.transform.position;
        previous = firstStand.transform.position;
        rb = GetComponent<Rigidbody>();
        error = GameObject.Find("error");
        errorObject = error.transform.GetChild(0).gameObject;
        //clip = effects.transform.GetChild(0).GetComponent<AudioSource>();
        errorTxt=errorObject.transform.GetChild(1).GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation=rotationOrigin;
        if (!onHold)
        {
            transform.position = new Vector3(cords.x,transform.position.y,cords.z);
        }
        //checkObjectUp();
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "container")
        {
            onHold=false;
            temp = other.name;
            
            cords = other.transform.position;
        }
        if (other.name == "floor")
        {
            resetPosition();
            errorObject.SetActive(true);
            errorTxt.text="Error: Can't use the floor. These statues are sacred.";
            Invoke("killText",2f);
        }
        
    }
    public void freezeBlock()
    {
        rb.constraints = RigidbodyConstraints.FreezePosition;
        rb.isKinematic=true;
    }
    public void unfreeze()
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.isKinematic=false;
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.transform.name == "HanoiRing")
        {
            previous=cords;
            holderName = temp;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.tag == "container")
        {
            cords = transform.position;
            onHold=true;
        }
  
    }
    public void held()
    {
        
    }
   
    public void resetPosition()
    {
        cords = previous;
        transform.position= new Vector3(previous.x,6f,previous.z);
    }
    void killText()
    {
        errorObject.SetActive(false);
        errorTxt.text="";
    }
    /*
    void checkObjectUp()
    {
        Vector3 p1 = transform.position + new Vector3(.8f,0,0);
        Vector3 p2 = transform.position + new Vector3(-.8f,0,0);
        Vector3 p3 = transform.position + new Vector3(0,0,.8f);
        Vector3 p4 = transform.position + new Vector3(0,0,-.8f);
        RaycastHit hit;
        if(Physics.Raycast(transform.position,transform.forward,out hit, 1f))
        {
            Destroy(transform.GetComponent<Rigidbody>());
            //moveable=false;
            //Debug.Log("hit");
        }
        else if (Physics.Raycast(p1,transform.forward,out hit, 1f))
        {
            Destroy(transform.GetComponent<Rigidbody>());
        }
        else if (Physics.Raycast(p2,transform.forward,out hit, 1f))
        {
            Destroy(transform.GetComponent<Rigidbody>());
        }
        else if (Physics.Raycast(p3,transform.forward,out hit, 1f))
        {
            Destroy(transform.GetComponent<Rigidbody>());
        }
        else if (Physics.Raycast(p4,transform.forward,out hit, 1f))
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
    */
     

}
