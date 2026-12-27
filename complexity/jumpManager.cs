using UnityEngine;
using System.Collections.Generic;
public class jumpManager : MonoBehaviour
{

    List<GameObject> validBlocks = new List<GameObject>();
    public GameObject looper,trav,trap,guide;
    public level5Tutorial t5;
    Vector3 travOrigin,targetPos,originPoint;
    int target=0,playerTarget=2;
    float timer=1f,distance;
    public int memoryCount=5,val=0;
    //Color col = new Color(1f,1f,1f,.5f);
    Color origCol;
    Color col = Color.blue;
    Rigidbody trapRb;
    Color col2 = Color.red;
    public bool active=false,detected=false,colorChange=false;
    bool transformed=false;
    MeshRenderer rend;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //trap = GameObject.Find("traps").transform.GetChild(0).gameObject;
        trapRb = trap.GetComponent<Rigidbody>();
        foreach(Transform child in transform)
        {
            if (!child.name.Contains("Cube"))
            {
                validBlocks.Add(child.gameObject);
            }
        }
        validBlocks.Sort((a, b) =>
        {
           int n1 = int.Parse(a.transform.name);
           int n2 = int.Parse(b.transform.name);
           return n1.CompareTo(n2); 
        });
        foreach(GameObject obj in validBlocks)
        {
            Debug.Log(obj.transform.name);
        }
        rend=validBlocks[target].GetComponent<MeshRenderer>();
        travOrigin = trav.transform.position;
        targetPos = validBlocks[target].transform.position;
        targetPos.y = travOrigin.y;
        distance = Vector3.Distance(targetPos,travOrigin);
        origCol = rend.material.color;
        originPoint = travOrigin;
    }

    // Update is called once per frame
    void Update()
    {
        if (colorChange && !transformed)
        {
            ultraVioletShit();
            transformed=true;
        }
        if (active&&!detected&&memoryCount==1)
        {
            distance = Vector3.Distance(targetPos,trav.transform.position);
        if (distance >= 0.05f)
        {
            trav.transform.position = Vector3.MoveTowards(trav.transform.position,targetPos,Time.deltaTime*10f);
            
        }
        if (distance <= .05f&&target<validBlocks.Count-1)
        {
            rend.material.color = col;
                if (target > 0)
                {
                    MeshRenderer prev = validBlocks[target-1].GetComponent<MeshRenderer>();
                    prev.material.color=origCol;
                }
            target++;
            targetPos = validBlocks[target].transform.position;
            targetPos.y = travOrigin.y;
            rend = validBlocks[target].GetComponent<MeshRenderer>();
            active=false;
        }
        if (distance <= .05f && target == validBlocks.Count - 1)
        {
            // Reset the block we're leaving (the real last block) before jumping the index,
            // otherwise rend keeps pointing at this block after target is reassigned below.
            rend.material.color = origCol;

            target = int.Parse(looper.transform.name)-1;
            targetPos = validBlocks[target].transform.position;
            targetPos.y = travOrigin.y;

            // Keep rend in sync with the new target so the next coloring/reset logic
            // in the block above operates on the correct block instead of the old one.
            rend = validBlocks[target].GetComponent<MeshRenderer>();
        }
        }
        if (active && memoryCount > 1)
        {
            distance = Vector3.Distance(targetPos,trav.transform.position);
        if (distance >= 0.05f)
        {
            trav.transform.position = Vector3.MoveTowards(trav.transform.position,targetPos,Time.deltaTime*3f);
            
        }
        if (distance <= .05f&&target<memoryCount)
        {
            rend.material.color = col;
                /*
                if (target > 0)
                {
                    MeshRenderer prev = validBlocks[target-1].GetComponent<MeshRenderer>();
                    prev.material.color=origCol;
                }
                */
            target++;
            targetPos = validBlocks[target].transform.position;
            targetPos.y = travOrigin.y;
            rend = validBlocks[target].GetComponent<MeshRenderer>();
            //active=false;
        }
            if (memoryCount == target)
            {
                active=false;
            }
        }
    }
    public void verifyBlock(int blkName)
    {
        if (memoryCount == 1)
        {
            if (blkName == target)
        {
            active=false;
            rend=validBlocks[target-1].GetComponent<MeshRenderer>();
            rend.material.color = col2;
            detected=true;
            val=1;
        }
        if(blkName == playerTarget)
        {
            active=true;
            playerTarget+=2;
            t5.progressIndicator(.25f,.05f);
        }
        if (playerTarget >= validBlocks.Count)
        {
            int buf = int.Parse(looper.transform.name)+playerTarget-validBlocks.Count;
            playerTarget=buf-1;
            //t5.currentProgres = 3.5f;
            //t5.percentProgress = 1.75f;
        }
        }
    }
    public void ultraVioletShit()
    {
        Debug.Log("cc");
        foreach(Transform child in transform)
        {
            if (child.gameObject.GetComponent<MeshRenderer>() != null)
            {
                MeshRenderer me = child.GetComponent<MeshRenderer>();
                me.material.color = Color.purple;
            }
        }
        guide.SetActive(true);
    }
    public void TrapActivate()
    {
        trapRb.useGravity = true;
    }
    public void resetPos()
    {
        trav.transform.position = originPoint;
        target=0;
        travOrigin = originPoint;
        targetPos = validBlocks[target].transform.position;
        targetPos.y = travOrigin.y;
        distance = Vector3.Distance(targetPos,travOrigin);
        if (transformed)
        {
            foreach(Transform child in transform)
        {
            if (child.gameObject.GetComponent<MeshRenderer>() != null)
            {
                MeshRenderer me = child.GetComponent<MeshRenderer>();
                me.material.color = Color.purple;
            }
        }
        }
        else
        {
            foreach(Transform child in transform)
        {
            rend = child.GetComponent<MeshRenderer>();
            rend.material.color = origCol;
        }
        }
        
        rend = validBlocks[0].GetComponent<MeshRenderer>();
    }
}