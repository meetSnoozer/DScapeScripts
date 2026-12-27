using UnityEngine;

public class t2BNode : MonoBehaviour
{
    public GameObject pointer1,pointer2;
    t3BNode pScript1,pScript2;
    public bool active = false;
    int currentVal = 0;
    GameObject rootObject;
    BinaryRoot rootHandler;
    float rotation = 40f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (pointer1 != null)
        {
            pScript1 = pointer1.GetComponent<t3BNode>();
        }
        if (pointer2 != null)
        {
            pScript2 = pointer2.GetComponent<t3BNode>();
        }
        
        rootObject = GameObject.Find("TreeCircuit");
        rootHandler = rootObject.GetComponent<BinaryRoot>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void resetBelow()
    {
        for(int i = 0; i < 4; i++)
        {
            foreach(Transform child in rootObject.transform.GetChild(i+2))
            {
                child.GetChild(0).gameObject.SetActive(false);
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
    public void localMove()
    {
        if (pointer1 == null && pointer2 == null)
        {
            return;
        }
        pointer2.transform.GetChild(0).gameObject.SetActive(false);
        pointer1.transform.GetChild(0).gameObject.SetActive(true);
        pScript1.localMove();

    }
    public void movePointer()
    {
        if (active)
        {
            resetBelow();
            if (pScript1 == null || pScript2 == null)
            {
                return;
            }
            ;
        switch (currentVal)
        {
            case 0:
                pointer1.transform.GetChild(0).gameObject.SetActive(true);
                pointer2.transform.GetChild(0).gameObject.SetActive(false);
                pScript1.active=true;
                currentVal=1;
                break;
            case 1:
                pointer2.transform.GetChild(0).gameObject.SetActive(true);
                pointer1.transform.GetChild(0).gameObject.SetActive(false);
                pScript2.active=true;
                currentVal=0;
                break;
            
                
        }
        if (rotation == 40f)
        {
            transform.rotation = Quaternion.Euler(140f, transform.eulerAngles.y, transform.eulerAngles.z);
        }
        else
        {
            transform.rotation = Quaternion.Euler(40f, transform.eulerAngles.y, transform.eulerAngles.z);
        }
        }
        
    }
}
