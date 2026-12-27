using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public class queueSpawner : MonoBehaviour
{
    public GameObject yellow,red,green,blue,purple,indicator,nextIndicator;
    public Transform slots;
    Text errorTxt;
    GameObject errorObj;
    int containers=0;
    List<GameObject> blocks = new List<GameObject>();
    List<int> queue1 = new List<int>
    {
        3,1,4,0,2,1,4,0,3,2
    };
    List<int> queue2 = new List<int>
    {
        2,0,1,3,4,2,3,0,1,4
    };
    List<int> queue3 = new List<int>
    {
        1,3,2,4,0,3,1,2,4,0
    };
List<int> d1 = new List<int> {  3, 4, 1, 4, 0, 3 };

// Dispenser 2 (8 containers)
List<int> d2 = new List<int> { 2, 2, 3, 1, 3, 2 };

// Dispenser 3 (9 containers)
List<int> d3 = new List<int> { 1, 0, 4, 1, 2, 1, 0, 4, 0 };


    List<int> activeQueue;
    
    public int index=0;
    
    void Start()
    {
        GameObject err = GameObject.Find("error");
        errorObj = err.transform.GetChild(0).gameObject;
        errorTxt = errorObj.transform.GetChild(1).GetComponent<Text>();
        blocks.Add(yellow); //0
        blocks.Add(red); //1
        blocks.Add(green); //2
        blocks.Add(blue); //3
        blocks.Add(purple); //4
       switch (transform.name)
            {
                case "Queue Button 1":
                    activeQueue = d1;
                    break;
                case "Queue Button 2":
                    activeQueue = d2;
                    break;
                case "Queue Button 3":
                    activeQueue = d3;
                    break;
            }
        foreach(Transform child in indicator.transform)
            {
                if (blocks[activeQueue[index]].transform.name.Contains(child.name))
                {
                    child.gameObject.SetActive(true);
                }
                else
                {
                    child.gameObject.SetActive(false);
                }
            }
        nextBlocks();
    }
    
   
    void Update()
    {
        containers = slots.GetChild(0).childCount + slots.GetChild(1).childCount + slots.GetChild(2).childCount;
    }
    public void GetBasket()
    {
        Debug.Log(containers);
        if (containers<3&& index<activeQueue.Count)
        {
            //Instantiate(blocks[index],transform.GetChild(0).position,Quaternion.identity);
            foreach(Transform child in slots)
            {
                if (child.childCount == 0)
                {
                    Vector3 pos = new Vector3(child.position.x,child.position.y+1f,child.position.z);
                    GameObject cont = Instantiate(blocks[activeQueue[index]],pos,Quaternion.identity);
                    cont.transform.SetParent(child);
                    break;
                }
            }
            if (index == activeQueue.Count-1)
            {
                indicator.SetActive(false);
            }
            index++;
            foreach(Transform child in indicator.transform)
            {
                if (blocks[activeQueue[index]].transform.name.Contains(child.name))
                {
                    child.gameObject.SetActive(true);
                }
                else
                {
                    child.gameObject.SetActive(false);
                }
            }
            
            nextBlocks();
        }
        else
        {
            if (containers >= 3)
            {
                errorObj.SetActive(true);
                errorTxt.text="Queue Slots are currently unavailable.";
                Debug.Log("Queue Slots are currently unavailable.");
                Invoke("killText",4f);
            }
            if(index == activeQueue.Count)
            {
                errorObj.SetActive(true);
                errorTxt.text="No more items in this queue.";
                Invoke("killText",4f);
            }
        }
    }
    public void updateDisplay()
    {
        index = 0;
        foreach(Transform child in indicator.transform)
            {
                if (blocks[activeQueue[index]].transform.name.Contains(child.name))
                {
                    child.gameObject.SetActive(true);
                }
                else
                {
                    child.gameObject.SetActive(false);
                }
            }
        nextBlocks();
    }
    void nextBlocks()
    {
        for(int i = 0; i < 3; i++)
        {
            int target = index+i+1;
            Transform blk = nextIndicator.transform.GetChild(i);
            if (target < activeQueue.Count)
            {
                string clrName = blocks[activeQueue[target]].name;
                foreach(Transform child in blk)
                {
                    if (clrName.Contains(child.name))
                    {
                        child.gameObject.SetActive(true);
                    }
                    else
                    {
                        child.gameObject.SetActive(false);
                    }
                }
            }
            else
            {
                blk.gameObject.SetActive(false);
            }
        }
    }
    void killText()
    {
        errorObj.SetActive(false);
        errorTxt.text="";
    }
}
