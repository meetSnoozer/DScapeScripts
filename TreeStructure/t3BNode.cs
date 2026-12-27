using UnityEngine;

public class t3BNode : MonoBehaviour
{
     public GameObject pointer1,pointer2;
    t4BNode pScript1,pScript2;
    GameObject rootObject;
    public bool active = false;
    BinaryRoot rootHandler;
    int currentVal = 0;
    float rotation = 45f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (pointer1 != null)
        {
            pScript1 = pointer1.GetComponent<t4BNode>();
        }
        if (pointer2 != null)
        {
            pScript2 = pointer2.GetComponent<t4BNode>();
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
        for(int i = 0; i < 2; i++)
        {
            foreach(Transform child in rootObject.transform.GetChild(i+3))
            {
                child.GetChild(0).gameObject.SetActive(false);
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
        Debug.Log("l3");
    }
    public void movePointer()
    {
        if (active)
        {
            resetBelow();
            if (pointer2 == null||pointer1==null)
        {
            return;
        }
            if (pointer1 == pointer2)
            {
                pointer1.transform.GetChild(0).gameObject.SetActive(true);
                pScript1.active=true;
                return;
            }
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
        if (pointer1 == pointer2)
        {
            return;
        }
        if (rotation == 45f)
        {
            transform.rotation = Quaternion.Euler(135f, transform.eulerAngles.y, transform.eulerAngles.z);
        }
        else
        {
            transform.rotation = Quaternion.Euler(45f, transform.eulerAngles.y, transform.eulerAngles.z);
        }
        }
    }
}
