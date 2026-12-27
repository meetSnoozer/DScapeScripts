using UnityEngine;

public class multiplayerBSTHandle : MonoBehaviour
{
    public mutualButtonSc d1,d2;
    public void resetNodeStatus()
    {
        foreach (Transform child in transform)
        {
            multiplayerTreeBSTNode node = child.GetComponent<multiplayerTreeBSTNode>();
            if (node != null)
            {
                node.deactivateNode();
            }
        }
    }
    public void checkNodes(){
        string combo = "";
        foreach (Transform child in transform)
        {
            multiplayerTreeBSTNode node = child.GetComponent<multiplayerTreeBSTNode>();
            if (node != null)
            {
                combo+=$"{node.val}";
            }
        }
        if(combo=="253041"){
            Debug.Log("nice");
            d1.opend1();
            d2.opend1();
        }
    }
}