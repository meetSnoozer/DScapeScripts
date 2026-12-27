using UnityEngine;

public class blkMove : MonoBehaviour
{
    public bool active=true;
    float spd=1f,origin,target;
    public float nVal=1f;
    bool gd = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        origin = transform.position.y;
        target = origin-6f;
    }

    // Update is called once per frame
    void Update()
    {
        if (active)
        {
            transform.position = new Vector3(transform.position.x,transform.position.y-spd*Time.deltaTime*nVal,transform.position.z);
        }
        if (active && transform.position.y >= origin && !gd)
        {
            spd=1f;
            gd = true;
        }
        if(active && transform.position.y<=target && gd)
        {
            spd = -1f;
            gd = false;
        }
    }
}
