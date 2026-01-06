using UnityEngine;
using System.Collections.Generic;

public class inviWall : MonoBehaviour
{
    Transform obstraction;
    public Transform target;
    List<Transform> obstractedList = new List<Transform>();
    //Transform[] obstractedList ={};
    int n =0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void LateUpdate()
    {
        seeThrough();
    }
    void seeThrough()
    {
        RaycastHit hit;
        if(Physics.Raycast(transform.position,target.position-transform.position,out hit, 10f))
        {
            if (hit.collider.gameObject.tag != "Player")
            {
                obstraction = hit.transform;
                obstraction.gameObject.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                obstractedList.Add(obstraction);
            }
            else
            {
             foreach(Transform obj in obstractedList)
                {
                     obj.gameObject.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }

                obstractedList = new List<Transform>();
                }  

        }
    }
}
