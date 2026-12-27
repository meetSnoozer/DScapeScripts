using UnityEngine;

public class merger : MonoBehaviour
{
    public level1Tutorial tutorial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
         int buffer = 1;
        foreach(Transform child in transform)
        {
            //float adjust = buffer*1.5f;
            //Vector3 pos = transform.position+transform.up*adjust;
            Vector3 pos = transform.position;
            //pos.y+=1.75f*buffer;
            pos.x+=.5f;
            pos.z-=2.5f*buffer;
            
            child.transform.position =pos;
            child.localRotation = Quaternion.Euler(0f,0f,0f);
            buffer++;
        }
        if (buffer == 3)
        {
            tutorial.mergeCheck();
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "container")
        {
            other.transform.SetParent(transform,true);
            Destroy(other.gameObject.GetComponent<Rigidbody>());
        }
    }
}
