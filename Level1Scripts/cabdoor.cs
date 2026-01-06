using UnityEngine;

public class cabdoor : MonoBehaviour
{
    bool open = false;
    Vector3 pos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void openCabinet()
    {
        if (!open)
        {
            pos = transform.position;
            pos+=new Vector3(-1f,0,-1f);
            transform.position = pos;
            //transform.rotation = new Quaternion(0,90f,0,0);
            transform.localRotation = Quaternion.Euler(0,90,0);
            open=true;
        }
        else
        {
            pos = transform.position;
            pos+=new Vector3(1f,0,1f);
            transform.position = pos;
            transform.rotation = new Quaternion(0,0,0,0);
            open=false;
        }
    }
}
