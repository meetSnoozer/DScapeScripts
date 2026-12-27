using UnityEngine;
using System.Collections.Generic;
public class HanoiProgressWatch : MonoBehaviour
{
    public level2Tutorial tutorial;
    List<float> scales = new List<float>();
    public int sCount=0;
    void OnTriggerEnter(Collider other){
        if(other.transform.name=="HanoiRing"){
            HanoiRingScripts ringSc = other.transform.GetComponent<HanoiRingScripts>();
            if (!scales.Contains(ringSc.scalex))
        {
            scales.Add(ringSc.scalex);
        }
        }
        tutorial.currentProgres=1.25f*(scales.Count-1);
        tutorial.percentProgress = .25f*(scales.Count-1);
        sCount = scales.Count;
    }
    void OnTriggerExit(Collider other){
        if(other.transform.name=="HanoiRing"){
            HanoiRingScripts ringSc = other.transform.GetComponent<HanoiRingScripts>();
            scales.Remove(ringSc.scalex);
        }
        tutorial.currentProgres=1.25f*(scales.Count-1);
        tutorial.percentProgress = .25f*(scales.Count-1);
        sCount = scales.Count;
    }
}
