using UnityEngine;
using System.Collections.Generic;
using System.Linq;
public class orderCheck : MonoBehaviour
{
    string st="";
    string target= "Yellow BottleGreen BottlePink BottlePink BottleGreen BottleGreen BottlePink BottleYellow BottleYellow BottleGreen Bottle";
    public GameObject door;
    public List<GameObject> items = new List<GameObject>();
    bool done = false,changed=false;
   public List<string> bottles = new List<string>();
   public level1Tutorial tutorial;
    //public List<string> bottles = new List<string>();
    //List<string> target;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       //target= new List<string> { "Green Bottle", "Yellow Bottle", "Yellow Bottle", "Pink Bottle","Green Bottle","Green Bottle", "Pink Bottle", "Pink Bottle","Green Bottle", "Yellow Bottle"};
    }

    // Update is called once per frame
    void Update()
    {
        if (st == target)
        {
            door.SetActive(false);
          
        }
        if (done && !changed)
        {
            tutorial.scissorView();
            changed=true;
        }
    }
    void OnTriggerEnter(Collider other)
    {   
        st="";
        items.Add(other.gameObject);
        var ordered = items
            .OrderBy(item => item.transform.position.z)
            .ToList();
        
        foreach (var item in ordered)
        {
            st+=item.transform.name;
            
        }
        if (st == target)
        {
            door.SetActive(false);
            //tutorial.scissorView();
            done=true;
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
            st+=item.transform.name;
        }

        if (st == target)
        {
            door.SetActive(false);
            done=true;
            //tutorial.scissorView();
        }
    }
    void checkStats()
    {
        string st = "";
        foreach(GameObject obj in items)
        {
            st+=obj.name;

        }

    }
}
