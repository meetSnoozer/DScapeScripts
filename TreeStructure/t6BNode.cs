using UnityEngine;
using System.Collections;
public class t6BNode : MonoBehaviour
{
    public bool open=false;
    public Transform door;
    bool tested = false;
    float rotY=0f,targetY=0f,rotationDuration=1f;
    Vector3 origPos,targetPos;
    GameObject tutorialHandle;
    level4Tutorial tutorial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        origPos = door.position;
        targetPos = new Vector3(origPos.x-.7f,origPos.y,origPos.z+.7f);
        tutorialHandle = GameObject.Find("levelTutorial");
        tutorial = tutorialHandle.GetComponent<level4Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        if (open)
        {
            door.eulerAngles = new Vector3(0f,90f,0f);
            door.position = targetPos;
            if (!tutorial.invComplete)
        {
            tutorial.tree2Open();
        }
        if (tutorial.lightActive && !tested)
        {
            tutorial.tree2Activated();
        }
        tested = tutorial.lightActive;
        }
        else
        {
            door.eulerAngles = new Vector3(0f,0f,0f);
            door.position = origPos;
        }
    }
    public void localMove()
    {
        transform.GetChild(0).gameObject.SetActive(true);
        Debug.Log("open");
        
        open=true;
        
    }
   
}
