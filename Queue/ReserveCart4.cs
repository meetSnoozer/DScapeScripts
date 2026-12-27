
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;
public class ReserveCart4 : MonoBehaviour
{
    public TrackScript trackManager;
    public link link;
       public SplineContainer spline;
       public SplineContainer spline2;
       SplineContainer current;
    public float speed = 15f;
    public bool faceForward = true;
    public bool loop = true;
    bool moveable=true,shiftin=false;
    float t=.22f,tt,shifter;
    float splineLength;
    
    void Start()
    {
        float distance = SplineUtility.GetNearestPoint(spline.Splines[0], transform.position, out float3 nearest,out tt);
        current = spline;
    }
    void Update()
    {
        if (moveable)
        {
            if (link.connected)
            {
                speed = trackManager.speed;
            }
            else
            {
                speed=0f;
            }
        }
        if (!link.connected)
        {
            transform.gameObject.AddComponent<Rigidbody>();
        }
        if (spline == null) return;

        float splineLength = current.CalculateLength();

        // Convert speed (meters/sec) to normalized spline t
        t += (speed / splineLength) * Time.deltaTime;

        if (loop)
            t %= 1f;
        else
            t = Mathf.Clamp01(t);

        Vector3 position = current.EvaluatePosition(t);
        Vector3 pos2= current.EvaluatePosition(tt);
        if (moveable)
        {
            transform.position = position;
        }
        if(!moveable){transform.position=pos2;}
        //transform.position = position;
        if (faceForward)
        {
            Vector3 tangent = current.EvaluateTangent(t);
            if (tangent != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(tangent);
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            shiftin=true;
        }
        DetectFront();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.name == "cart")
        {
            Destroy(transform.GetComponent<Rigidbody>());
            t=tt;
            moveable=true;
            speed=15f;
        }
        if (other.name == "Junction"&&shiftin)
        {
            /*
            if (current == spline)
            {
                current=spline2;
                t=0f;
            }*/
             if (current == spline)
            {
                speed=0f;
                Invoke("ChangeTrack",.1f);
            }
            
            
            shiftin=false;
            
        }
        if(other.name=="Exit Junction" && current==spline2)
        {
            current=spline;
            t=.405f;
            
        }
        if (other.name == "Link")
        {
            link.EditLink();
            Destroy(transform.GetComponent<Rigidbody>());
        }
    }
    void DetectFront()
    {
        RaycastHit hit;
        if(Physics.Raycast(transform.position,transform.forward,out hit, 5f))
        {
            //Debug.Log(hit.transform.name);
            speed = 15f;
        }
        else
        {
            speed=25f;
        }
    }
    void ChangeTrack()
    {
        current=spline2;
                t=0f;
        speed=15;
    }
   
}
