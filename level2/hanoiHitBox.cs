using UnityEngine;
using UnityEngine.UI;
public class hanoiHitBox : MonoBehaviour
{
    public HanoiRingScripts hanoiRing;
    Text errorTxt;
    GameObject effects,errorObject,error;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        error = GameObject.Find("error");
        errorObject = error.transform.GetChild(0).gameObject;
        //clip = effects.transform.GetChild(0).GetComponent<AudioSource>();
        errorTxt=errorObject.transform.GetChild(1).GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (hanoiRing != null)
        {
            if (other.name == "HanoiRing")
        {
            if (other.transform.localScale.x < hanoiRing.scalex)
            {
                hanoiRing.resetPosition();
                errorObject.SetActive(true);
                errorTxt.text="Error: Invalid move (Can't place bigger blocks on top of smaller ones)";
                Invoke("killText",3f);
            }
        }
        }
        
    }
    void OnTriggerStay(Collider other)
    {
        if (hanoiRing != null)
        {
            if (other.name == "HanoiRing")
        {
            if (other.transform.localScale.x > hanoiRing.scalex)
            {
                Rigidbody rb = other.gameObject.GetComponent<Rigidbody>();
                rb.constraints = RigidbodyConstraints.FreezeAll;
            }
        }
        }
        
    }
    void OnTriggerExit(Collider other)
    {
        if (other.name == "HanoiRing")
        {
            Rigidbody rb = other.gameObject.GetComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.None;
        }
    }
    void killText()
    {
        errorObject.SetActive(false);
        errorTxt.text="";
    }
}
