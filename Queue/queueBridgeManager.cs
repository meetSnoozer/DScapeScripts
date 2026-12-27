using UnityEngine;
using System.Collections.Generic;
public class queueBridgeManager : MonoBehaviour
{   
    public level3Tutorial tutorial;
    Transform bposition;
    List<GameObject> bridgeFrags = new List<GameObject>();
    List<string> colorOrder = new List<string>()
    {
        "green","blue","red","yellow","green","blue","red","green","blue","yellow","red","green","blue","red","green","red"
    };
    void Start()
    {
        bposition = GameObject.Find("blocksPosition").transform;
    }
    public void addBridgeFrag(GameObject bFrag)
    {
        bridgeFrags.Add(bFrag);
        /*
        
        
        */
        int bLength = bridgeFrags.Count;
        //bFrag.transform.SetParent(bposition.GetChild(bLength));
        //bFrag.transform.localPosition = Vector3.zero;
        for(int i = 0; i < bLength; i++)
        {
            bridgeFrags[i].transform.SetParent(bposition.GetChild(bLength-i));
            bridgeFrags[i].transform.localPosition = Vector3.zero;
            
        }
        checkOrder(bridgeFrags[bLength-1].name);
    }
    void checkOrder(string bName)
    {
        int bLength = bridgeFrags.Count;
        tutorial.progressIndicator(0.3125f,1/16f);
        if (!bName.Contains(colorOrder[bLength - 1]))
        {
            tutorial.currentProgres = 0f;
        tutorial.percentProgress = 0f;
        foreach(GameObject bFrag in bridgeFrags)
            {
                Rigidbody tempRB = bFrag.GetComponent<Rigidbody>();
                tempRB.useGravity = true;
            }
        bridgeFrags.Clear();   
        };
        Debug.Log("check");
        
    }
}
