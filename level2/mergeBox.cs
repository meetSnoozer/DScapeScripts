using UnityEngine;

public class mergeBox : MonoBehaviour
{
     bool onConnect = false;
     bool change=false;
    public int mergeIndex=0;
    Rigidbody rb;
    Quaternion origrotation;
    public string blockId;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        blockId = transform.GetChild(0).name;
        Debug.Log(blockId);
        int counter=0;
        foreach(Transform child in transform)
        {
            if (child.name != "check")
            {
                chainBox box = child.GetComponent<chainBox>();
            box.selfIndex=counter;
            counter++;
            }
        }
        rb=GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        origrotation=transform.rotation;
    }
    void Update()
    {

        
    }
    void OnCollisionEnter(Collision collision)
    {
       ContactPoint contact = collision.contacts[0];

Vector3 direction = contact.point - transform.position;

float dot = Vector3.Dot(direction.normalized, transform.right);

        if (collision.transform.tag == "mergeBox" && dot>.7f)
        {
            
            mergeBox chain = collision.gameObject.GetComponent<mergeBox>();
            collision.transform.SetParent(transform);
            /*
            
            transform.position = collision.transform.position;
            transform.SetParent(collision.transform);*/

        // position it after the last box

            updateIndex(0);
        }
        
    }
   public void updateIndex(int ind)
{
    int counter = ind * 4;

    foreach (Transform child in transform)
    {
        chainBox box = child.GetComponent<chainBox>();

        if (box != null)  // <- add this check
        {
            box.selfIndex = counter;
            counter++;
        }
    }
}
    Transform GetLastBox(Transform root)
{
    Transform last = root;

    while (last.childCount > 0)
    {
        Transform next = null;

        foreach (Transform child in last)
        {
            if (child.GetComponent<mergeBox>() != null)
            {
                next = child;
                break;
            }
        }

        if (next == null)
            break;

        last = next;
    }

    return last;
}
}
