using UnityEngine;

public class sortStarter : MonoBehaviour
{
    public quickSorter srt;
    public Transform s1,s2;
    level5Tutorial t5;
    GameObject handle;
    public bool active = false;
    bool sorting = false;
    //Collider c1,c2;
    int pivot = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       handle = GameObject.Find("levelHandle");
        t5= handle.GetComponent<level5Tutorial>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void initiateSort()
    {
        if (active)
        {
            if (!sorting)
            {
                Invoke("startSorting",1f);
            }
            if (sorting)
            {
                srt.cancelSort();
                sorting = false;
            }
            
        }
        else
        {
            if (!t5.buttonsPowered)
            {
                t5.unpowered();
            }
        }
    }
    void startSorting()
    {srt.removeGravity();
        srt.preserveItems();
        
        srt.pivot = int.Parse(s1.GetChild(s1.childCount-1).name);
        //srr.removeGravity();
        srt.StartQuickSort();
        srt.sorting = true;
        sorting = true;
        //srr.preserveItems();
        
        //srr.pivot = int.Parse(s1.GetChild(s1.childCount-1).name);
        
        //srr.StartQuickSort();
        //srt.changePos(0,2);
        //srt.repositionChildren();
    }
}
