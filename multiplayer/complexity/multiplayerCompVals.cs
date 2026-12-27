using UnityEngine;
using System.Collections.Generic;
using System.Linq;
public class multiplayerCompVals : MonoBehaviour
{
    public mutualButtonSc d1,d2;
    List<string> order = new List<string>{
        "o (1)","o (1)","o (1)","o (1)","o (1)","o (1)"
    };
    List<string> dispTxt = new List<string>{
        "o (1)",
        "o (log n)",
        "o (n)",
        "o (n^2)",
        "o (2^n)",
        "o (n!)"
    };
    List<string> correctOrder = new List<string>{
        "o (n)",
        "o (n^2)",
        "o (n!)",
        "o (log n)",
        "o (1)",
        "o (2^n)"
    };
    public void updateVals(){
        int c=0;
        foreach(Transform child in transform){
            multiplayerCompMatching tp = child.GetChild(0).GetComponent<multiplayerCompMatching>();
            int vv = tp.cIndex;
            order[c] = dispTxt[vv];
            Debug.Log(order[c]);
            c++;
        }
        bool areSame = order.SequenceEqual(correctOrder);
        if(areSame){
            Debug.Log("nice");
            d1.opend1();
            d2.opend1();
        }
    }
}
