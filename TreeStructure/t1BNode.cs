using UnityEngine;

public class t1BNode : MonoBehaviour
{
    public bool active = false;
    public GameObject pointer1,pointer2;
    GameObject rootObject;
    BinaryRoot rootHandler;
    t2BNode pScript1,pScript2;
    int currentVal = 0;
    float rotation = 30f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pScript1 = pointer1.GetComponent<t2BNode>();
        pScript2 = pointer2.GetComponent<t2BNode>();
        rootObject = GameObject.Find("TreeCircuit");
        rootHandler = rootObject.GetComponent<BinaryRoot>();
        pointer2.transform.GetChild(0).gameObject.SetActive(false);
        pointer1.transform.GetChild(0).gameObject.SetActive(true);
        pScript1.localMove();
        Debug.Log("l1");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void resetBelow()
    {
        for(int i = 0; i < 5; i++)
        {
            foreach(Transform child in rootObject.transform.GetChild(i+1))
            {
                child.GetChild(0).gameObject.SetActive(false);
            }
        }
        foreach(Transform child in rootObject.transform.GetChild(1))
        {
            if (child.transform.GetComponent<t2BNode>() != null)
            {
                t2BNode node = child.transform.GetComponent<t2BNode>();
                node.active=false;
            }
        }
        foreach(Transform child in rootObject.transform.GetChild(2))
        {
            if (child.transform.GetComponent<t3BNode>() != null)
            {
                t3BNode node = child.transform.GetComponent<t3BNode>();
                node.active=false;
            }
        }
        foreach(Transform child in rootObject.transform.GetChild(3))
        {
            if (child.transform.GetComponent<t4BNode>() != null)
            {
                t4BNode node = child.transform.GetComponent<t4BNode>();
                node.active=false;
            }
        }
        foreach(Transform child in rootObject.transform.GetChild(4))
        {
            if (child.transform.GetComponent<t5BNode>() != null)
            {
                t5BNode node = child.transform.GetComponent<t5BNode>();
                node.active=false;
            }
        }
        


    }
    public void movePointer()
    {
        resetBelow();
        switch (currentVal)
        {
            case 0:
                pointer1.transform.GetChild(0).gameObject.SetActive(false);
                pointer2.transform.GetChild(0).gameObject.SetActive(true);
                currentVal=1;
                pScript2.active=true;
                //pScript2.localMove();
                break;
            case 1:
                pointer2.transform.GetChild(0).gameObject.SetActive(false);
                pointer1.transform.GetChild(0).gameObject.SetActive(true);
                currentVal=0;
                pScript1.active=true;
                //pScript1.localMove();
                break;
            
                
        }
        
        if (rotation == 30f)
        {
            transform.rotation = Quaternion.Euler(150f, transform.eulerAngles.y, transform.eulerAngles.z);
            //rootHandler.modifyPath("111111");
        }
        else
        {
            transform.rotation = Quaternion.Euler(30f, transform.eulerAngles.y, transform.eulerAngles.z);
            //rootHandler.modifyPath("000000");
        }
    }
}
