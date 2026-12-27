using UnityEngine;

public class pyraStep : MonoBehaviour
{
    Vector3 pos;
    public boxCounterTriangle tBox;
    int offset=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        offset = tBox.getCount();
        transform.position = new Vector3(pos.x,pos.y+offset*2,pos.z);
    }

}
