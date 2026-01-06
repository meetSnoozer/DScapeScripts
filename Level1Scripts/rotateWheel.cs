using UnityEngine;
using System.Collections.Generic;
public class rotateWheel : MonoBehaviour
{

    public Transform wheel1,wheel2,wheel3;
    bool rotating = false;
    List<Transform> wheelList;
    float rot = 0,w1=0,w2=0,w3=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        List<Transform> wheelList=new List<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (rot >= 90f)
        {
            rot=0;
            rotating=false;
            List<Transform> wheelList=new List<Transform>();
            w1=0;
            w2=0;
            w3=0;
            
        }
        if (rotating)
        {
            
            wheel1.Rotate(0,-50*Time.deltaTime*w1,0);
            wheel2.Rotate(0,-50*Time.deltaTime*w2,0);
            wheel3.Rotate(0,-50*Time.deltaTime*w3,0);
            rot+=50*Time.deltaTime;
        }
    }
    public void rotateSomeWheel(string wheelName)
    {
     
        if (!rotating)
        {
            switch (wheelName)
        {
            case "wheel1":
                w1=1;
                w2=1;
                rotating=true;
                break;
            case "wheel2":
                w1=1;
                w2=1;
                w3=1;
                rotating=true;
                break;
            case "wheel3":
                w3=1;
                w2=1;
                rotating=true;
                break;    
        }
        }
    }
    void rotateSlow(Transform wheel)
    {
      
        Quaternion startRotation = wheel.rotation;
        Quaternion endRotation = Quaternion.Euler(wheel.rotation.eulerAngles.x+90,wheel.rotation.eulerAngles.y,wheel.rotation.eulerAngles.z);
        
            wheel.rotation = Quaternion.Lerp(startRotation,endRotation,5*Time.deltaTime);
            rot+=50*Time.deltaTime;
        
    }

}
