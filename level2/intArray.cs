using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public class intArray : MonoBehaviour
{
    public level1Tutorial tutorial;
    public List<GameObject> content = new List<GameObject>();
    int limit = 3;
    Rigidbody rb;
float launchForce = 10f;
AudioSource clip;
Text errorTxt;
GameObject effects,errorObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
void Start()
    {
        effects = GameObject.Find("SoundEffects");
        clip = effects.transform.GetChild(0).GetComponent<AudioSource>();
        GameObject err = GameObject.Find("err");
        errorObject = err.transform.GetChild(0).gameObject;
        errorTxt=errorObject.transform.GetChild(1).GetComponent<Text>();
    }
    void Launch()
{
    Vector3 launchDirection = (Vector3.up + -Vector3.right).normalized;
    rb.AddForce(launchDirection * launchForce, ForceMode.Impulse);
}
    void OnTriggerEnter(Collider other)
    {
        
        if (other.tag == "circle"||other.tag == "cube")
        {
            rb = other.GetComponent<Rigidbody>();
            clip.Play();
            errorObject.SetActive(true);
            errorTxt.text="Error Voice: Data Mismatch";
            Invoke("killText",2f);
            Launch();
        }
        if (content.Count >= 3)
        {
            errorObject.SetActive(true);
            errorTxt.text = "Error: Array size limit reached";
            Invoke("killText",2f);
            Launch();
        }
        if (other.tag == "pyra")
        {
            content.Add(other.gameObject);
        }

        
    }
    void OnTriggerStay(Collider other)
    {
        if (other.tag == "circle"||other.tag == "cube")
        {
            rb = other.GetComponent<Rigidbody>();
            Launch();
        }
        if (content.Count > 3)
        {
            Launch();
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.tag == "pyra")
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
