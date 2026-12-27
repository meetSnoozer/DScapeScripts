using UnityEngine;
using UnityEngine.UI;
public class HanoiRingScripts : MonoBehaviour
{
    public float rotationx=0f,scalex;
    Vector3 cords,previous;
    public string holderName,temp;
    bool onHold=false;
    public GameObject firstStand;
    Text errorTxt;
    GameObject effects,errorObject,error;
    string[] myNames = new string[] { "First", "Second" };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cords=firstStand.transform.position;
        previous = firstStand.transform.position;
        holderName = firstStand.name;
        temp = "";
        myNames[1] = firstStand.name;
        myNames[0]="";
        scalex = transform.localScale.x;
        error = GameObject.Find("error");
        errorObject = error.transform.GetChild(0).gameObject;
        //clip = effects.transform.GetChild(0).GetComponent<AudioSource>();
        errorTxt=errorObject.transform.GetChild(1).GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.localRotation = Quaternion.Euler(rotationx,0f,0f);
        if (!onHold)
        {
            transform.position = new Vector3(cords.x,transform.position.y,cords.z);
        }
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "container")
        {
            onHold=false;
            //temp = other.name;
            //myNames[0]=myNames[1];
            //myNames[1] = other.name;
            //temp = myNames[0];
            temp = holderName;
            holderName = other.name;
            cords = other.transform.position;

        }
       
        if (other.transform.name == "HanoiFloor"&&onHold)
        {
            resetPosition();
            errorObject.SetActive(true);
            errorTxt.text = "Error: Cannot put the blocks on the floor, thats cheating.";
            Invoke("killText",3f);
        }
        
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.transform.name == "HanoiRing" && other.transform.localScale.x > scalex)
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
}
