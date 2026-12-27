using UnityEngine;

public class loopDetectionBox : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (transform.parent.name.Contains("Cube"))
        {
            transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        Transform par = transform.parent;
        jumpManager jumper = par.parent.GetComponent<jumpManager>();
        if (other.tag == "Player")
        {
            if (transform.parent.name.Contains("Cube"))
            {
            jumper.TrapActivate();
            }
            else
            {
            jumper.verifyBlock(int.Parse(par.transform.name));
            }
        }
    }
}
