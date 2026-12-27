using UnityEngine;
using TMPro;
using System.Collections.Generic;
public class multiplayerCompMatching : MonoBehaviour
{
    public int cIndex = 0;
    List<string> dispTxt = new List<string>{
        "o (1)",
        "o (log n)",
        "o (n)",
        "o (n^2)",
        "o (2^n)",
        "o (n!)"
    };
    public TextMeshPro textComponent;
    multiplayerCompVals vals;
    void Start(){
        GameObject tObj = transform.GetChild(1).gameObject;
        textComponent = tObj.GetComponent<TextMeshPro>();
        GameObject vObj = GameObject.Find("Matching");
        vals = vObj.GetComponent<multiplayerCompVals>();
    }
    public void changeDisp(int val){
        Debug.Log("work");
        cIndex += val;
        if(cIndex==6){
            cIndex=0;
        }
        if(cIndex==-1){
            cIndex=5;
        }
        textComponent.text = dispTxt[cIndex];
        vals.updateVals();
    }
}
