using UnityEngine;

public class TableStash : MonoBehaviour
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
            pos.x += 2.2f;
            pos.y -= 2.8f;
            transform.position=pos;
            transform.localRotation = Quaternion.Euler(0,0,0);
            opened=false;
        }
        else
        {
            Vector3 pos = transform.position;
            pos.x -= 2.2f;
            pos.y += 2.8f;
            transform.position=pos;
            transform.localRotation = Quaternion.Euler(0,0,90f);
            opened=true;
        }
    }

}
