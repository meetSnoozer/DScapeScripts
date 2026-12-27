using UnityEngine;

public class multiplayerTreeBSTCodeCheck : MonoBehaviour
{
    public mutualButtonSc d1,d2;
    public void checkCombo(){
        string cc = "";
        foreach (Transform item in transform)
        {
            multiplayerBSTIndex itemSc = item.GetComponent<multiplayerBSTIndex>();
            cc+=$"{itemSc.cVal}";
        }
        if(cc=="612593"){
            Debug.Log("nice work");
            d1.opend1();
            d2.opend1();
        }
    }
}
