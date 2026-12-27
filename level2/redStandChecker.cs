using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using UnityEngine.UI;
public class redStandChecker : MonoBehaviour
{
    public bool allRed=false;
    public int red=0;
    public int count = 0;
    int contents = 0;
    List<string> names=new List<string>();
    Collider[] hitColliders;
    Text errorTxt;
    GameObject effects,errorObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject err = GameObject.Find("error");   
        errorObject = err.transform.GetChild(0).gameObject;
        //clip = effects.transform.GetChild(0).GetComponent<AudioSource>();
        errorTxt=errorObject.GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        count = 0;
        names = new List<string>();
        red=0;
        hitColliders = Physics.OverlapSphere(transform.position, 3f);
        hitColliders = hitColliders
            .OrderBy(c => c.transform.position.y)
            .ToArray();
    foreach (Collider hit in hitColliders)
    {

    GameObject target = hit.gameObject;
            if (target.name.Contains("Red")&&target.transform.tag=="ladder")
            {
                names.Add(target.name);
                statueBlocks statue = target.GetComponent<statueBlocks>();
                if (!statue.onHold)
                {
                    red++;
                }
                
            }
    // Perform checks or actions on target
    }
        if (red == 4&&names[0]=="Red Bottom"&&names[1]=="Red Middle"&&names[2]=="Red Chest"&&names[3]=="Red Head")
        {
            allRed=true;
        }
        if (names[0]=="Red Bottom")
        {
            count++;
        }
        if (names[1]=="Red Middle")
        {
            count++;
        }
        if (names[2]=="Red Chest")
        {
            count++;
        }
        if (names[3]=="Red Head")
        {
            count++;
        }
    }
void killText()
    {
        errorTxt.text="";
    }
}
