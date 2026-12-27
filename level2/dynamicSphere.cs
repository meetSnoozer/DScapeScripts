using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
public class dynamicSphere : MonoBehaviour
{
    
    List<GameObject> content = new List<GameObject>();
    Vector3 scaleSt;
    public int offset = 0;
   Rigidbody rb;
 float launchForce = 10f;
 AudioSource clip;
Text errorTxt;
GameObject effects,errorObject;


void Launch()
{
    Vector3 launchDirection = (Vector3.up + -Vector3.right).normalized;
    rb.AddForce(launchDirection * launchForce, ForceMode.Impulse);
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
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "circle")
        {
            content.Add(other.gameObject);
        }
        if (other.tag == "pyra"||other.tag == "cube")
        {
            rb = other.GetComponent<Rigidbody>();
            clip.Play();
            errorObject.SetActive(true);
            errorTxt.text="Error Voice: Data Mismatch";
            Invoke("killText",2f);
            Launch();
        }
    }
    void OnTriggerStay(Collider other)
    {
        if (other.tag == "cube"||other.tag == "pyra")
        {
            rb = other.GetComponent<Rigidbody>();
            Launch();
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.tag == "circle")
        {
            content.Remove(other.gameObject);
        }
    }
    void killText()
    {
        errorObject.SetActive(false);
        errorTxt.text="";
    }
}
