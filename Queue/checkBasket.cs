using UnityEngine;
using System.Collections.Generic;
public class checkBasket : MonoBehaviour
{
    List<string> content = new List<string>();
    public Transform cartSlot;
    level3Tutorial tutorial;
    int garbage=0;
    bool detected =false;
    string parentName="";
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject manager = GameObject.Find("Manager");
        tutorial = manager.GetComponent<level3Tutorial>();
        rb = transform.parent.gameObject.GetComponent<Rigidbody>();
        switch (transform.parent.name)
        {
            case "Blue 1":
                parentName = "Blue";
                break;
            case "Green 1":
                parentName = "Green";
                break;
            case "Red 1":
                parentName = "Red";
                break;
            case "Purple 1":
                parentName = "Purple";
                break;
            case "Yellow 1":
                parentName = "Yellow";
                break;
                
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (garbage == 5)
        {
            transform.parent.SetParent(null);
            rb.linearVelocity = Vector3.forward*10f;
            Rigidbody parentRb = transform.parent.gameObject.GetComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.None;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            transform.gameObject.tag="Untagged";
            if(!detected){
                tutorial.progressIndicator((1/15f)*5f,(1/15f));
            }
            
            detected = true;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        /**/
        
    }
    public void updateGarbage()
    {
        cartSlot.GetChild(garbage).gameObject.SetActive(true);
        garbage++;
    }
}
