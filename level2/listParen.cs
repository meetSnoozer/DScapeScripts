using UnityEngine;

public class listParen : MonoBehaviour
{public int upperBound=0;
public level1Tutorial tutorial;
string blockName;
string target;
public bool maxed= false;
int limit;

    //public float buffer = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        blockName = transform.name;
        switch (blockName)
        {
            case "Int Container":
                target = "Int";
                limit =3;
                break;
            case "String Container":
                target = "String";
                limit = 5;
                break;
            case "Boolean Container":
                target = "Boolean";
                limit=7;
                break;
            default:
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.localRotation = Quaternion.Euler(0f,0f,0f);
        int buffer = 1;
        foreach(Transform child in transform)
        {

            //float adjust = buffer*1.5f;
            //Vector3 pos = transform.position+transform.up*adjust;
            Vector3 pos = transform.position;
            pos.y+=1.75f*buffer;
            pos.x+=1f;
            pos.z+=1f;
            
            child.transform.position =pos;
            child.localRotation = Quaternion.Euler(0f,0f,0f);
            buffer++;
        }
        if ((int)buffer > upperBound)
        {
            upperBound=(int)buffer;
        }
        maxed = limit==upperBound;
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.transform.name == target && upperBound<limit)
        {
            other.transform.SetParent(transform,true);
            Destroy(other.gameObject.GetComponent<Rigidbody>());
            tutorial.add=true;
            tutorial.remove = true;
        }
        if (other.transform.name != target && !tutorial.dataType && other.transform.tag=="tutorialBlock")
        {
            tutorial.dataTypeTxt();
            tutorial.dtypeCheck();
        }
        if (upperBound >= limit && other.transform.name==target&& !tutorial.sizeLimit)
        {   
            tutorial.limitReached();
            tutorial.limitCheck();

        }
        /*
        if (other.transform.tag == "container")
        {
            if (transform.parent == null && other.transform.parent == null)
            {
                GameObject parent = new GameObject("Parent");
                transform.SetParent(parent.transform);
                other.transform.SetParent(parent.transform);
            }
            else if (other.transform.parent != null)
            {
                transform.SetParent(other.transform.parent);
            }
            else
            {
                other.transform.SetParent(transform.parent);
            }
        }
         if (other.transform.tag == "container")
        {
            listParen paren = other.transform.GetComponent<listParen>();
            if (limit > paren.limit)
            {
                foreach(Transform child in other.transform)
            {
                child.SetParent(transform);
            }
            }
            else
            {
                foreach(Transform child in transform)
            {
                child.SetParent(other.transform);
            }
            }
            
        }
        */
       
    }
}
