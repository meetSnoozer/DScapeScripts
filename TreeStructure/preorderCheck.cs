using UnityEngine;
using System.Collections.Generic;
public class preorderCheck : MonoBehaviour
{
    public GameObject door;
    GameObject tutorialHandle;
    level4Tutorial tutorial;
    List<string> treeOrder = new List<string>{
        "0","1","2","9","5","7","6","8","4","12","3","11","10"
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
            tutorial.preorderDone();
            open=true;
            tutorial.closeTab();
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
            order+=cString;
            ind++;
        }
        if (order == "0129576841231110")
        {
            ordered=true;
        }
        if(!ordered){
            tutorial.currentProgres = count/13f * 5f;
            tutorial.percentProgress = count/13f;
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
