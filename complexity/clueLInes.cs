using UnityEngine;

public class clueLInes : MonoBehaviour
{
    public LineRenderer line;
      public Transform connectingObj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        line.positionCount = 2;
       
    }

    // Update is called once per frame
    void Update()
    {
         line.SetPosition(0,connectingObj.position);
        line.SetPosition(1,transform.position);
    }
}
