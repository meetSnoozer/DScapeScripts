using UnityEngine;

public class multiplayerCompButton : MonoBehaviour
{
    multiplayerWaveManager mng;
    GameObject mngObj;
    void Start(){
        mngObj = GameObject.Find("adjust");
        mng = mngObj.GetComponent<multiplayerWaveManager>();
    }
    public void complexityButtonFunc(){
        Debug.Log("pressed");
        if(transform.name=="Add"){
            mng.adjustWaves(1);
        }
        if(transform.name=="Subtract"){
            mng.adjustWaves(-1);
        }
        if(transform.name=="Arrow Right"){
            multiplayerCompMatching parentSc = transform.parent.GetComponent<multiplayerCompMatching>();
            parentSc.changeDisp(1);
        }
        if(transform.name=="Arrow Left"){
            multiplayerCompMatching parentSc = transform.parent.GetComponent<multiplayerCompMatching>();
            parentSc.changeDisp(-1);
        }
    }
}
