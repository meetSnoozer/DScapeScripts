using UnityEngine;

public class loopDoor : MonoBehaviour
{
    public jumpManager j1;
    level5Tutorial t5;
    GameObject handle;
    int dCount=0;
    bool unlocked=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        handle = GameObject.Find("levelHandle");
        t5= handle.GetComponent<level5Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        //dCount = 0;
        dCount = j1.val;
        if (dCount == 1 && !unlocked)
        {
            unlocked = true;
            t5.room2Done();
        }
        if (unlocked)
        {
            transform.position = new Vector3(transform.position.x,transform.position.y,transform.position.z-Time.deltaTime*5f);
        }
    }
}
