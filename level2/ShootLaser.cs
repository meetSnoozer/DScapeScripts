using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Text.RegularExpressions;
public class ShootLaser : MonoBehaviour
{
    public Material material;
    laserSource laser;
    GameObject indicator;
    level5Tutorial t5;
    GameObject handle;
    public int bouncesRemaining = 100;
    public mParent mirrors;
    bool active = true;
    public sortStarter sorter;
    string lastCombo="";
    public int tCount=0,cCount=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        indicator = GameObject.Find("indicator wire");
        handle = GameObject.Find("levelHandle");
        t5= handle.GetComponent<level5Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        int cCount = 0;
        Destroy(GameObject.Find("LaserBeam"));
        
        if (mirrors.bounce>=0)
        {
            mirrors.resetStatus();
        }
        if (mirrors.bounce >= 0 && !mirrors.vec)
        {
            laser = new laserSource(transform.position,transform.forward,material);
        }
        
        
        if (mirrors.vec)
        {
            laser = new laserSource(transform.position,transform.forward,material);
            
        }
        
        if (laser.currentCombo != lastCombo)
        {
            Debug.Log(laser.currentCombo);
            lastCombo = laser.currentCombo;
        }
        ;
        int count = Regex.Matches(lastCombo, "mirror2").Count;
        //if (lastCombo == "mirror2mirror4mirror8mirror1mirror6mirror2")
        if (lastCombo.Contains("mirror2")&&lastCombo.Contains("mirror4")&&lastCombo.Contains("mirror8")&&lastCombo.Contains("mirror1")&&lastCombo.Contains("mirror6"))
        
        {
            indicator.transform.GetChild(0).gameObject.SetActive(false);
            indicator.transform.GetChild(1).gameObject.SetActive(true);
            sorter.active = true;
            t5.mirrorsFixed=true;
            t5.p2=.6f;
            t5.b2=3f;
        }
        
        if(lastCombo.Contains("mirror2")){
            cCount++;
        }
        if(lastCombo.Contains("mirror4")){
            cCount++;
        }
        if(lastCombo.Contains("mirror8")){
            cCount++;
        }
        if(lastCombo.Contains("mirror1")){
            cCount++;
        }
        if(lastCombo.Contains("mirror6")){
            cCount++;
        }
        if(count>=2){
            cCount++;
        }
        t5.b2=(cCount*.5f);
        t5.p2=(cCount*.1f);
        if(tCount<cCount){
            
        tCount=cCount;
        }
        
        
        laser.currentCombo="";
    }
}

