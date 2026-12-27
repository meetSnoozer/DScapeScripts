using UnityEngine;
using System.Collections.Generic;
using System.Linq;
public class chainCheck : MonoBehaviour
{
  
    string coloredOrder,currentOrder;
    public GameObject door;
    public Transform hooks;
    GameObject tutorialHandle;
    level4Tutorial tutorial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tutorialHandle = GameObject.Find("levelTutorial");
        tutorial = tutorialHandle.GetComponent<level4Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        //checkHangingChains();
        
    }
   public void checkHangingChains()
    {
        coloredOrder="";
        foreach (Transform chain in hooks)
        {
            if (chain.GetChild(1).childCount >0)
            {
                coloredOrder+=chain.GetChild(1).GetChild(0).GetChild(0).name+",";
            }
        }
        if (coloredOrder == "89,73,61,85,39,92,45,52,11,18,"&&coloredOrder!=currentOrder)
        {
            door.SetActive(false);
            tutorial.treeRoom();
            //Destroy(this.gameObject);
            currentOrder=coloredOrder;
            this.enabled=false;
        }
    }
}
