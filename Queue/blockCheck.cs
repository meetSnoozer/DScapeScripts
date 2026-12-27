using UnityEngine;
using System.Collections.Generic;
public class blockCheck : MonoBehaviour
{
    List<Collider> blockers = new List<Collider>();
    List<Collider> Oriblockers = new List<Collider>();
    GameObject manager;
    level3Tutorial tutorial;
    int totalBlockers = 0;
    float tm = 0f;
    public bool unblocked = false,secondStage=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = GameObject.Find("Manager");
        tutorial = manager.GetComponent<level3Tutorial>();
        int progress = PlayerPrefs.GetInt("level3progress",0);
        if(progress>=2){
            unblocked=true;
            secondStage = true;
        }
        if(progress==1){
            secondStage = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        tm+=Time.deltaTime;
        
    }
    void OnTriggerStay(Collider other)
{
    if (other.transform.name.Contains("car") && !blockers.Contains(other))
    {
        blockers.Add(other);
    }
    if(blockers.Count>totalBlockers&&tm<3f&& !Oriblockers.Contains(other)){
        totalBlockers = blockers.Count;
        Oriblockers.Add(other);
    }
}
    void OnTriggerExit(Collider other)
    {
        if (blockers.Contains(other))
        {
            blockers.Remove(other);
            
            if(!unblocked&&secondStage&&Oriblockers.Contains(other)){
                //tutorial.progressIndicator(.83f,.16f);
                Debug.Log(other.name);
                tutorial.currentProgres = (totalBlockers-blockers.Count)*1f/totalBlockers*5f;
                tutorial.percentProgress = (totalBlockers-blockers.Count)*1f/totalBlockers*1f;
            }
            //tutorial.progressIndicator((totalBlockers-blockers.Count)/totalBlockers*5f,(totalBlockers-blockers.Count)/totalBlockers*1f);
        }
        if (blockers.Count == 0)
        {
            tutorial.blockersRemoved();
            unblocked = true;
        }
    } 
}
