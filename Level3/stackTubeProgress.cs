using UnityEngine;

public class stackTubeProgress : MonoBehaviour
{
    public level2Tutorial tutorial;
    int blockers = 6;
    bool blocked = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        blockers = transform.childCount-1;
        if(blocked && tutorial.coloredBlocks){
            tutorial.currentProgres = (6-blockers)*5f*(1/6);
            tutorial.percentProgress = (6-blockers)/6f;
        }
        if(transform.childCount==0){
            blocked=false;
        }
    }
}
