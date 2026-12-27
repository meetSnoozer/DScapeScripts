using UnityEngine;

public class gearSlot : MonoBehaviour
{
    float current = 90f,len=0f,offs=0;
    GameObject indicator;
    level5Tutorial t5;
    GameObject handle;
    public sortStarter sorter;
    public GameObject connector;
    bool connected=false,fix=false;
    Vector3 origScale,origPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        handle = GameObject.Find("levelHandle");
        t5= handle.GetComponent<level5Tutorial>();
        indicator = GameObject.Find("indicator");
        if (connector != null)
        {
            origScale = connector.transform.localScale;
            origPos = connector.transform.position;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        //if(transform.GetChild())
        if(transform.name=="Gear Slot")
        {
            int count =0;
            current-=Time.deltaTime*10f;
            transform.rotation = Quaternion.Euler(
            current,
            90f,
            -90f
        );
        Transform ss1 = GameObject.Find("Gear Slot").transform;
        Transform ss2 = GameObject.Find("Gear Slot 2").transform;
        Transform ss3 = GameObject.Find("Gear Slot 3").transform;
        if(ss1.childCount == 1 && ss1.GetChild(0).name=="Good Gear"){
            count++;
        }
        if(ss2.childCount == 1 && ss2.GetChild(0).name=="Good Gear"){
            count++;
        }
        if(ss3.childCount == 1 && ss3.GetChild(0).name=="Good Gear"){
            count++;
        }
        t5.b1=(count*.5f);
        t5.p1=(count*.1f);
        }
        else if(transform.name=="Gear Slot 2")
        {
            Transform s1 = GameObject.Find("Gear Slot").transform;
            Transform s3 = GameObject.Find("Gear Slot 3").transform;

            if (transform.childCount == 1 && s1.childCount == 1)
            {
                if(transform.GetChild(0).name=="Good Gear"&&s1.GetChild(0).name=="Good Gear")
            {
                current+=Time.deltaTime*10f;
            transform.rotation = Quaternion.Euler(
            current,
            90f,
            -90f);
            }
            }
            
        }
        else if(transform.name=="Gear Slot 3")
        {
            Transform s1 = GameObject.Find("Gear Slot").transform;
            Transform s2 = GameObject.Find("Gear Slot 2").transform;

            if (transform.childCount == 1 && s1.childCount == 1 && s2.childCount==1)
            {
                if(transform.GetChild(0).name=="Good Gear"&&s1.GetChild(0).name=="Good Gear"&&s2.GetChild(0).name=="Good Gear")
            {
                current-=Time.deltaTime*10f;
            transform.rotation = Quaternion.Euler(
            current,
            90f,
            -90f);
                    if (connector != null && !connected)
                    {
                        offs-=Time.deltaTime;
                        len+=Time.deltaTime;
                        origScale.z += Time.deltaTime*.01f;
                    origPos.x-=Time.deltaTime*.08f;
                    connector.transform.position = origPos;
                    connector.transform.localScale = origScale;
                    }
                    //connector.transform.position = new Vector3(origPos.x,origPos.y,origPos.z+offs);
                    

            }
            }
            
        }
        if (sorter != null && (current <= -90f||current >= 260f))
        {
            sorter.active=true;
            indicator.transform.GetChild(0).gameObject.SetActive(false);
            indicator.transform.GetChild(1).gameObject.SetActive(true);
            connected = true;
            t5.GearsOn = true;
        }
        
        

    }
}
