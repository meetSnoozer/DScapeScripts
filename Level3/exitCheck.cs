using UnityEngine;

public class exitCheck : MonoBehaviour
{
    public yellowstandChecker yellowstand;
    public redStandChecker redStand;
    public greyCheck greyStand;
    public blueChecker blueStand;
    public Animator ani1, ani2;
    GameObject manager;
    level2Tutorial tutorial;

    bool open=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager= GameObject.Find("Manager");
        tutorial = manager.GetComponent<level2Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        if(tutorial.lastStage){
            int total = yellowstand.count+redStand.count+blueStand.count+greyStand.count;
        tutorial.currentProgres = total/16*5f;
        tutorial.percentProgress = total/16f;
        }
        
        if (yellowstand.allYel && redStand.allRed&&greyStand.allGrey&&blueStand.allBlue)
        {
            open=true;
        }
        if (open)
        {
            tutorial.getOut();
            ani1.Play("New Animation",0,.25f);
            ani2.Play("door2",0,.25f);
            Destroy(this);
        }
        
    }
}
