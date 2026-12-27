using UnityEngine;
using System.Collections.Generic;
using System.Linq;
public class powerLineCheck : MonoBehaviour
{
    public level1Door1 door1;
    public GameObject door,mainDoor,door2,door3,door4,rightdoor;
    public level1Tutorial tutorial;
    public List<GameObject> items = new List<GameObject>();
    string st ="";
    string target="54321";
    bool done=false;
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.name == "Power Line")
        {
            st="";
        items.Add(other.gameObject);
        var ordered = items
            .OrderBy(item => item.transform.position.z)
            .ToList();
        
        foreach (var item in ordered)
        {
            mergeBox box = item.GetComponent<mergeBox>();
            st+=box.blockId;
            
        }
        Debug.Log(st);
        if(st.Length == 5)
        {
            if (st == target)
        {
            door.SetActive(false);
            rightdoor.SetActive(false);
            door1.powered=true;
            door2.SetActive(true);
            door3.SetActive(true);
            door4.SetActive(true);
            Destroy(mainDoor.gameObject);
            if (!done)
            {
                tutorial.mergeDone();
                done=true;
            }
        }
        else if ( st[0] == '2')
        {
          
            door.SetActive(true);
            door2.SetActive(false);
            door3.SetActive(true);
            door4.SetActive(true);
        }
        else if (st[0] == '3')
        {
           
            door.SetActive(true);
            door2.SetActive(true);
            door3.SetActive(false);
            door4.SetActive(true);
        }
            else
            {
                
            door.SetActive(true);
            door2.SetActive(true);
            door3.SetActive(true);
            door4.SetActive(false);
            }
        }
        
        }
   
    }
    void OnTriggerExit(Collider other)
    {
        st="";
items.Remove(other.gameObject);
        var ordered = items
            .OrderBy(item => item.transform.position.z)
            .ToList();
       
        foreach (var item in ordered)
        {
            mergeBox box = item.GetComponent<mergeBox>();
            st+=box.blockId;
        }
        
        if (st == target)
        {
            door.SetActive(false);
            mainDoor.SetActive(false);

        }
    }
    
}
