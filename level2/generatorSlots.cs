using UnityEngine;

public class generatorSlots : MonoBehaviour
{
    Transform slot,slot2,slot3,slot4;
    public int childrenCount = 0;
    public powerCharge power;
    bool powered=false;
    bool connected=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slot = transform.Find("Slot");
        slot2 = transform.Find("Slot2");
        slot3 = transform.Find("Slot3");
        slot4 = transform.Find("Slot4");
    }

    // Update is called once per frame
    void Update()
    {
        childrenCount=0;
        countRods();
        if (childrenCount == 4)
        {
            powered=true;
            transform.gameObject.AddComponent<Rigidbody>();
        }
        if (childrenCount < 4 && transform.GetComponent<Rigidbody>() != null)
        {
            Destroy(transform.GetComponent<Rigidbody>());
        }
    }
    public void putIn(Transform rod)
    {
        switch (childrenCount)
        {
            case 0:
            rod.transform.localRotation = Quaternion.Euler(0,0,0);
                rod.position = slot.position;
                rod.position = new Vector3(rod.position.x,rod.position.y-2f,rod.position.z);
                break;
            case 1:
            rod.transform.localRotation = Quaternion.Euler(0,0,0);
                rod.position = slot2.position;
                rod.position = new Vector3(rod.position.x,rod.position.y-2f,rod.position.z);
                break;
            case 2:
            rod.transform.localRotation = Quaternion.Euler(0,0,0);
                rod.position = slot3.position;
                rod.position = new Vector3(rod.position.x,rod.position.y-2f,rod.position.z);
                break;
            case 3:
            rod.transform.localRotation = Quaternion.Euler(0,0,0);
                rod.position = slot4.position;
                rod.position = new Vector3(rod.position.x,rod.position.y-2f,rod.position.z);
                
                break;
            default:
                break;
        }
    }
    void countRods()
    {
        foreach(Transform child in transform)
        {
            if(child.name=="Power Rod")
            {
                childrenCount++;
            }
        }
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.transform.parent.name == "GeneratorLine"&&!connected)
        {
            other.transform.GetComponent<Collider>().enabled = false;
            Destroy(transform.GetComponent<Rigidbody>());
            transform.SetParent(other.transform.parent);
            power.chargeUp();
            connected=true;
        }
    }
}
