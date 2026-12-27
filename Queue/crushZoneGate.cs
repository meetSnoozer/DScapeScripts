using UnityEngine;

public class crushZoneGate : MonoBehaviour
{
    public conveyorHandle handle;
    public conveyorSpawn spawn;
    public Transform gate;
    public level3Tutorial tutorial;
    bool p1Done=false,vwd=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (handle.clean && spawn.clean&&!p1Done)
        {
            p1Done=true;
        }
        if(p1Done){
            gate.position+= new Vector3(0,0,-5f*Time.deltaTime);
            transform.GetChild(0).gameObject.SetActive(false);
            transform.GetChild(1).gameObject.SetActive(true);
            if(!vwd){
                tutorial.viewExit();
                vwd = true;
            }
            
        }
    }
    public void skipPart(){
        p1Done = true;
    }
}
