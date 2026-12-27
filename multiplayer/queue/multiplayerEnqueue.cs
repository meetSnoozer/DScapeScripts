using UnityEngine;
using Photon.Pun;
public class multiplayerEnqueue : MonoBehaviourPun
{
    public Transform transferTube,mainTube,indicator1,indicator2,button1,button2;
    public transferTube button;
    public void enqueue()
    {
        if (button != null && !button.pressed)
        {
            // Broadcast the enqueue action to all players
            if (photonView != null)
            {
                photonView.RPC("ExecuteEnqueue", RpcTarget.AllBuffered);
            }
            else
            {
                ExecuteEnqueue(); // Fallback for offline testing
            }
        }
    }

    [PunRPC]
    void ExecuteEnqueue()
    {
        if (transferTube.childCount > 0)
        {
            Transform lastChild = transferTube.GetChild(0);
            
            // Reparent with worldPositionStays = true (to maintain scale as discussed earlier!)
            lastChild.SetParent(mainTube, true);
            lastChild.SetSiblingIndex(0);
            
            rearrangeChildren();
            checkOrder();
        }
    }

    void rearrangeChildren()
    {
        Transform current;
        for(int i = 0; i < mainTube.childCount; i++)
        {
            current = mainTube.GetChild(mainTube.childCount - i - 1);
            current.localPosition = new Vector3(0f, .8f - (.4f * i), 0f);
        }
    }

    void checkOrder()
    {
        Transform current, current1;
        int counter = 0;
        for(int i = 0; i < mainTube.childCount; i++)
        {
            // Safety check to make sure indicators have enough slots
            if (i >= indicator1.childCount || i >= indicator2.childCount) break;

            current = indicator1.GetChild(i);
            current1 = indicator2.GetChild(i);
            
            if (mainTube.GetChild(i).name.Contains(current.name))
            {
                current.GetChild(0).gameObject.SetActive(true);
                current1.GetChild(0).gameObject.SetActive(true);
                counter++;
            }
            else
            {
                current.GetChild(0).gameObject.SetActive(false);
                current1.GetChild(0).gameObject.SetActive(false);
            }
        }
        
        if (counter == 5)
        {
            button1.GetChild(0).gameObject.SetActive(false);
            button1.GetChild(1).gameObject.SetActive(true);
            button2.GetChild(0).gameObject.SetActive(false);
            button2.GetChild(1).gameObject.SetActive(true);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    /*
     public void enqueue()
    {
        if (!button.pressed)
        {
            Transform lastChild = transferTube.GetChild(0);
            //lastChild.position = releaseSlot.position;
            lastChild.SetParent(mainTube,true);
            lastChild.SetSiblingIndex(0);
            rearrangeChildren();
            checkOrder();
        }
    }
    void rearrangeChildren()
    {
        Transform current;
        for(int i = 0; i < mainTube.childCount; i++)
        {
            current = mainTube.GetChild(mainTube.childCount-i-1);
            current.localPosition = new Vector3(0f,.8f-(.4f*i),0f);
        }
    }
    void checkOrder()
    {
        Transform current,current1;
        int counter = 0;
        for(int i = 0; i < mainTube.childCount; i++)
        {
            current = indicator1.GetChild(i);
            current1 = indicator2.GetChild(i);
            
            if (mainTube.GetChild(i).name.Contains(current.name))
            {
                current.GetChild(0).gameObject.SetActive(true);
                current1.GetChild(0).gameObject.SetActive(true);
                counter++;
            }
            else
            {
                current.GetChild(0).gameObject.SetActive(false);
                current1.GetChild(0).gameObject.SetActive(false);
            }
        }
        if (counter == 5)
        {
            button1.GetChild(0).gameObject.SetActive(false);
            button1.GetChild(1).gameObject.SetActive(true);
            button2.GetChild(0).gameObject.SetActive(false);
            button2.GetChild(1).gameObject.SetActive(true);
            
        }
    }
    
    */
}
