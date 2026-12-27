using UnityEngine;

public class comBlocksControl : MonoBehaviour
{
    public GameObject b1,b2,b3,b4;
    float val = 0,y1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        y1 = b1.transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        val = transform.rotation.eulerAngles.x;
        b1.transform.position = new Vector3(b1.transform.position.x,y1-(val/30f*.5f),b1.transform.position.z);
    }
}
