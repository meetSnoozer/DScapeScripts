using UnityEngine;

public class pulleyScript : MonoBehaviour
{
    
    public LineRenderer line;
    public GameObject hook;
    public GameObject step;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        line.positionCount=3;
    }

    // Update is called once per frame
    void Update()
    {
        line.SetPosition(0,hook.transform.position);
        line.SetPosition(1,transform.position);
        line.SetPosition(2,step.transform.position);
        
    }
}
