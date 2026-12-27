using UnityEngine;
using System.Collections.Generic;
public class postOrderCheck : MonoBehaviour
{
       public GameObject door;
    GameObject tutorialHandle;
    level4Tutorial tutorial;
    List<string> treeOrder = new List<string>{
        "6","9","2","12","12","11","3","5","12","12","1","8","12","12","10","12","12"
    };
    bool ordered = false,open=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tutorialHandle = GameObject.Find("levelTutorial");
        tutorial = tutorialHandle.GetComponent<level4Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        if (ordered&&!open)
        {
            door.SetActive(false);
            tutorial.postOrderDone();
            open=true;
            tutorial.closeTab2();
        }
    }
    public void checkVals()
    {
        string order = "";
        int count = 0,ind=0;
        foreach(Transform child in transform)
        {
            int tmp = GetActiveChildIndex(child);
            string cString = $"{tmp}";
            if(cString==treeOrder[ind]) count++;
            order+=$"{tmp}";
            ind++;
        }
        if (order == "692121211351212181212101212")
        {
            ordered=true;
        }
        if(!ordered){
            tutorial.currentProgres = count/16.9f * 5f;
            tutorial.percentProgress = count/16.9f;
        }
        
        Debug.Log($"order: {order}");
    }
    int GetActiveChildIndex(Transform parent)
{
    for (int i = 0; i < parent.childCount; i++)
    {
        if (parent.GetChild(i).gameObject.activeSelf)
            return i;
    }
    return -1; // none active
}
}
