using UnityEngine;

public class drawer : MonoBehaviour
{
    bool opened=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void moveLayer()
    {
        if (opened)
        {
            Vector3 pos = transform.position;
            pos.x += 1.4f;
            transform.position=pos;
            opened=false;
        }
        else
        {
            Vector3 pos = transform.position;
            pos.x -= 1.4f;
            transform.position=pos;
            opened=true;
        }
    }

}
