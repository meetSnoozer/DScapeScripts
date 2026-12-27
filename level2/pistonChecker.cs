using UnityEngine;
using System.Collections.Generic;
using System.Linq;
public class pistonChecker : MonoBehaviour
{
    int currentIndex=1;
    tempCheck tempSlot;
    //public GameObject p1,p2,p3,p4,p5,p6,p7,p8,p9;
    List<GameObject> elements = new List<GameObject>();
    public GameObject door;
    GameObject manager;
    level1Tutorial tutorial;

    public bool open = false;
    List<string> orders = new List<string>
    {
        "1 9 8 2 7 3 6 5 4 ",
"1 8 9 2 7 3 6 5 4 ",
"1 2 8 9 7 3 6 5 4 ",
"1 2 7 8 9 3 6 5 4 ",
"1 2 3 7 8 9 6 5 4 ",
"1 2 3 6 7 8 9 5 4 ",
"1 2 3 5 6 7 8 9 4 ",
"1 2 3 4 5 6 7 8 9 "
    };
    string currentStatus="";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("delaySet",2f);
        GameObject tempObject = GameObject.Find("tempSlot");
        tempSlot = tempObject.GetComponent<tempCheck>();
        manager = GameObject.Find("GameStateManager");
        tutorial = manager.GetComponent<level1Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        logName();
        if (tempSlot.tempElement != ""&&tempSlot.iterationComplete)
        {
            unfreezeLeft(currentIndex);
            tempSlot.iterationComplete=false;
            tutorial.progressIndicator(2.5f/16f,.03125f);
        }
        if (currentStatus == orders[currentIndex - 1]&&tempSlot.tempElement=="")
        {
            currentIndex++;
            setMoveable(currentIndex);
            setPivot(currentIndex);
            tutorial.progressIndicator(1f/16f,0.01302f);
        }
        if(currentStatus=="1 2 3 4 5 6 7 8 9 "&&!open)
        {
            open=true;
            tutorial.sortingDone();
        }
        if(currentStatus!="1 2 3 4 5 6 7 8 9 ")
        {
            open=false;
            
        }
        door.SetActive(!open);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "piston")
        {
            elements.Add(other.gameObject);
        }
        SortByZ();
        tempSlot.iterationComplete=true;
    }
    void OnTriggerExit(Collider other)
    {
        if (other.tag == "piston")
        {
            elements.Remove(other.gameObject);
        }
        
        SortByZ();
    }
    void SortByZ() {
        // This creates a new sorted list and assigns it back to 'elements'
        elements = elements.OrderBy(obj => obj.transform.position.z).ToList();
    }
    void logName()
    {
        string st = "";
        foreach(GameObject piston in elements)
        {
            st+=piston.transform.name+" ";
        }
        currentStatus=st;
    }
    void setMoveable(int index)
    {
        if (index < 9)
        {
            pistonScript piston = elements[index].GetComponent<pistonScript>();
        piston.moveable=true;
        }
        
    }
    void setPivot(int index)
    {
        foreach(GameObject ele in elements)
        {
            pistonScript piston = ele.GetComponent<pistonScript>();
        piston.pivot=false;
        }
        if (index < 9)
        {
            pistonScript piston = elements[index].GetComponent<pistonScript>();
        piston.pivot=true;
        }
    }
    void delaySet()
    {
        setMoveable(1);
        setPivot(1);
    }
    void unfreezeLeft(int index)
    {
        for(int i = 0; i < index; i++)
        {
            setMoveable(i);
        }
    }
}
