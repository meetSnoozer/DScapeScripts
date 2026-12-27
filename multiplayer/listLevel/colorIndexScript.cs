using UnityEngine;
using Photon.Pun;
using System.Collections.Generic;
using System.Linq;
public class colorIndexScript : MonoBehaviourPun
{
    public indexIndicatorScript indexDisplay;
    public Transform buttons;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void indexEdit()
    {
        photonView.RPC("RPC_indexEdit",RpcTarget.All);
    }
[PunRPC]
    void RPC_indexEdit()
    {
        //string ord = "";
        if (transform.name == "Add")
        {
            indexDisplay.currentIndex++;
            indexDisplay.changeIndexValue();
        }
        else if (transform.name == "Subtract")
        {
            indexDisplay.currentIndex--;
            indexDisplay.changeIndexValue();
        }
        else
        {
            indexDisplay.changeIndexColor(transform.name);
            indexDisplay.colorOrder[indexDisplay.currentIndex]=transform.name;
        }
        //Debug.Log(ord);
        if (indexDisplay.colorOrder.SequenceEqual(indexDisplay.targetOrder))
        {
            //Debug.Log("Done");
            buttons.GetChild(0).gameObject.SetActive(false);
            buttons.GetChild(1).gameObject.SetActive(true);
            
        }
    }
}
