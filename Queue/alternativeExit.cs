using UnityEngine;

public class alternativeExit : MonoBehaviour
{
    public contentCheck red,yellow,blue;
    public level1Tutorial tutorial;
    public GameObject exitDoor;
    bool allSorted= false,done=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        allSorted = red.sorted&&yellow.sorted&&blue.sorted;
        exitDoor.SetActive(!allSorted);
        if (allSorted && !done)
        {
            tutorial.lezgo();
            done=true;
        }
    }
    public void resetList()
    {
        red.clearList();
        yellow.clearList();
        blue.clearList();
    }
}
