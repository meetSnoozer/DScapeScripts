using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public class dynamicPyra : MonoBehaviour
{
    
    public List<GameObject> content = new List<GameObject>();
    Vector3 scaleSt;
    public int offset = 0;
Rigidbody rb,parentRb;
float launchForce = 10f;

AudioSource clip;
Text errorTxt;
GameObject effects,errorObject;

void Launch()
{
    Vector3 launchDirection = (Vector3.up + -Vector3.right).normalized;
    rb.AddForce(launchDirection * launchForce, ForceMode.Impulse);
    //parentRb = GetComponentInParent<Rigidbody>();
}

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scaleSt = transform.parent.localScale;
        effects = GameObject.Find("SoundEffects");
        clip = effects.transform.GetChild(0).GetComponent<AudioSource>();
        GameObject err = GameObject.Find("err");
        errorObject = err.transform.GetChild(0).gameObject;
        errorTxt=errorObject.transform.GetChild(1).GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        offset = content.Count;
        transform.parent.localScale = new Vector3(scaleSt.x+.1f*offset,scaleSt.y+.1f*offset,scaleSt.z+.1f*offset);
        //parentRb.mass=offset;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "pyra")
        {
            content.Add(other.gameObject);
            //other.transform.SetParent(transform);
            //other.transform.localScale=new Vector3(0.5f, 0.5f, 0.5f);
        }
        if (other.tag == "circle"||other.tag == "cube")
        {
            rb = other.GetComponent<Rigidbody>();
            clip.Play();
            errorTxt.text="Error Voice: Data Mismatch";
            errorObject.SetActive(true);
            Invoke("killText",2f);
            Launch();
        }
    }
    void OnTriggerStay(Collider other)
    {
        if (other.tag == "circle"||other.tag == "cube")
        {
            rb = other.GetComponent<Rigidbody>();
            Launch();
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.tag == "pyra")
        {
            content.Remove(other.gameObject);
            //other.transform.SetParent(null);
            //other.transform.localScale=new Vector3(1f, 1f, 1f);
        }
    }
    void killText()
    {
        errorObject.SetActive(false);
        errorTxt.text="";
    }
}
