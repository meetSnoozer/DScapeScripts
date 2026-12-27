using UnityEngine;

public class cabDoor1 : MonoBehaviour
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
            pos.x += 3.2f;
            pos.z -= 2.83f;
            transform.position=pos;
            transform.localRotation = Quaternion.Euler(0,0,0);
            opened=false;
        }
        else
        {
            Vector3 pos = transform.position;
            pos.x -= 3.2f;
            pos.z += 2.83f;
            transform.position=pos;
            transform.localRotation = Quaternion.Euler(0,120,0);
            opened=true;
        }
    }
}
