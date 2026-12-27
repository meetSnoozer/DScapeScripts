using UnityEngine;

public class WordTreeHandle : MonoBehaviour
{
    public GameObject door;
    Vector3 doorpos;
    float timer=3f;
    int child=2,cIndex=0,cLevel=0,buffer=0;
    public string combo = "",correctCombo;
    public bool doorUnlocked=false;
    public bool root=false;
    bool alreadyInvalid = false;
    GameObject tutorialHandle;
    level4Tutorial tutorial;
    Transform activeSet;
 void Start()
    {
        activeSet = transform.GetChild(0).GetChild(0);
        doorpos = door.transform.position;
        tutorialHandle = GameObject.Find("levelTutorial");
        tutorial = tutorialHandle.GetComponent<level4Tutorial>();
        correctCombo = transform.name=="green" ? "0000" : "2111";
    }
void Update()
    {
        
        if (combo.Length == 4 && combo != correctCombo && !alreadyInvalid)
        {
            invalidIndicator();
            alreadyInvalid=true;
            if (combo == "0001")
            {
                tutorial.obviousTrap();
            }
            else
            {
                tutorial.wrongPassword();
            }
            
        }
        if (combo == correctCombo && !doorUnlocked)
        {
            tutorial.progressIndicator(2.5f,.5f);
            doorUnlocked=true;
            unlockIndicator();
            //tutorial.openDoor1();
        }
        if (root&&timer>=0f&&transform.name=="green")
        {
            doorpos = new Vector3(doorpos.x+5f*Time.deltaTime,doorpos.y,doorpos.z);
            door.transform.position=doorpos;
            timer-=Time.deltaTime;
        }
        /*
        
        */
        
        
    }
    public void moveNodeCursorRight()
    {
        if (child > cIndex)
        {
            cIndex++;
            foreach(Transform child in activeSet)
            {
                child.gameObject.SetActive(false);
            }
            activeSet.GetChild(cIndex).gameObject.SetActive(true);
        }
    }
    public void moveNodeCursorLeft()
    {
        if (0 < cIndex)
        {
            cIndex--;
            foreach(Transform child in activeSet)
            {
                child.gameObject.SetActive(false);
            }
            activeSet.GetChild(cIndex).gameObject.SetActive(true);
        }
    }
    public void resetTree()
    {
        for(int i = 0; i < 4; i++)
        {
            foreach(Transform sub in transform.GetChild(i))
            {
                sub.gameObject.SetActive(false);
            }
        }
        foreach(Transform child in transform.GetChild(0).GetChild(0))
        {
            child.gameObject.SetActive(false);
        }
        activeSet = transform.GetChild(0).GetChild(0);
        activeSet.GetChild(0).gameObject.SetActive(true);
        activeSet.gameObject.SetActive(true);
        buffer=0;
        child=3;
        cIndex=0;
        cLevel=0;
        combo ="";
        alreadyInvalid=false;
        resetIndicator();
    }
    public void cursorDown()
    {
        combo+=cIndex.ToString();
        buffer+=cIndex;
        child=1;
        cIndex=0;
        cLevel++;
        Debug.Log(combo);
        //Debug.Log(combo.Length);
        activeSet = transform.GetChild(cLevel).GetChild(buffer);
        activeSet.gameObject.SetActive(true);
        activeSet.GetChild(1).gameObject.SetActive(false);
        
    }
    public void unlockIndicator()
    {
        for(int i = 0; i < 4; i++)
        {
            foreach(Transform set in transform.GetChild(i))
            {
                foreach(Transform group in set)
                {
                    foreach(Transform line in group)
                    {
                        line.gameObject.SetActive(false);
                    }
                }
            }
        }
        for(int i = 0; i < 4; i++)
        {
            foreach(Transform set in transform.GetChild(i))
            {
                foreach(Transform group in set)
                {
                    foreach(Transform line in group)
                    {
                        if (line.name == "green")
                        {
                            line.gameObject.SetActive(true);
                        }
                    }
                }
            }
        }
    }
    void invalidIndicator()
    {
        for(int i = 0; i < 4; i++)
        {
            foreach(Transform set in transform.GetChild(i))
            {
                foreach(Transform group in set)
                {
                    foreach(Transform line in group)
                    {
                        line.gameObject.SetActive(false);
                    }
                }
            }
        }
        for(int i = 0; i < 4; i++)
        {
            foreach(Transform set in transform.GetChild(i))
            {
                foreach(Transform group in set)
                {
                    foreach(Transform line in group)
                    {
                        if (line.name == "red")
                        {
                            line.gameObject.SetActive(true);
                        }
                    }
                }
            }
        }
    }
    void resetIndicator()
    {
        for(int i = 0; i < 4; i++)
        {
            foreach(Transform set in transform.GetChild(i))
            {
                foreach(Transform group in set)
                {
                    foreach(Transform line in group)
                    {
                        line.gameObject.SetActive(false);
                    }
                }
            }
        }
        for(int i = 0; i < 4; i++)
        {
            foreach(Transform set in transform.GetChild(i))
            {
                foreach(Transform group in set)
                {
                    foreach(Transform line in group)
                    {
                        if (line.name == "Cube")
                        {
                            line.gameObject.SetActive(true);
                        }
                    }
                }
            }
        }
    }
    // Update is called once per frame
}
