using UnityEngine;
using System.Collections.Generic;
public class OpenEndDoor : MonoBehaviour
{
public level1Tutorial tutorial;
public bool open=false;
int chargedBattery = 0;
public GameObject s1,s2,s3;
List<GameObject> slots = new List<GameObject>();
float offset = .325f;
int offby=0;
public Animator d1,d2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slots.Add(s1);
   slots.Add(s2);
   slots.Add(s3);

    }

    // Update is called once per frame
    void Update()
    {
        offby=0;
        chargedBattery=0;
        foreach(Transform child in transform)
        {
            if (child.transform.tag == "chargedKey")
            {
                chargedBattery++;
            }
            child.transform.position = slots[offby].transform.position;
            child.transform.rotation = this.transform.rotation;
            offby++;
        }
        if (chargedBattery == 3)
        {
            open=true;
            tutorial.lastRoom();
        }
        if (open)
        {
            d1.Play("exitDoor1",0,.25f);
            d2.Play("exitDoor2",0,.25f);
            open=false;
            Destroy(this);
        }
    }
}
