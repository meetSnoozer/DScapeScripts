using UnityEngine;

public class t4BNode : MonoBehaviour
{
    public GameObject pointer1,pointer2;
    t5BNode pScript1,pScript2;
    public bool active = false;
    GameObject rootObject;
    BinaryRoot rootHandler;
    int currentVal = 0;
    float rotation = 45f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (pointer1 != null)
        {
            pScript1 = pointer1.GetComponent<t5BNode>();
        }
        if (pointer2 != null)
        {
            pScript2 = pointer2.GetComponent<t5BNode>();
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
        foreach(Transform child in rootObject.transform.GetChild(5))
            {
                child.GetChild(0).gameObject.SetActive(false);
            }
        foreach(Transform child in rootObject.transform.GetChild(4))
            {
                child.GetChild(0).gameObject.SetActive(false);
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
        Debug.Log("l4");
    }
    public void movePointer()
    {
        if (active)
        {
             if (pointer2 == null||pointer2 == null)
        {
            return;
        }
        if (pointer1 == pointer2)
        {
            pointer1.transform.GetChild(0).gameObject.SetActive(true);
            pScript1.active=true;
            return;
        }
        resetBelow();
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
