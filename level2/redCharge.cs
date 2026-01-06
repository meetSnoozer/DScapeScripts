using UnityEngine;

public class redCharge : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    int count = 0;
    Vector3 slotPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slotPos = GameObject.Find("hitSlot").transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(count);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "charBlock")
        {
            Destroy(other.gameObject);
            count++;
        }
        else
        {
            Rigidbody rb = other.transform.GetComponent<Rigidbody>();
            rb.linearVelocity=new Vector3(0f,0f,0f);
            other.transform.position = slotPos;
        }
    }
}
