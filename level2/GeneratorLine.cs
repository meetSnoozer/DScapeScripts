using UnityEngine;

public class GeneratorLine : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int currentChild = 0;
        foreach(Transform child in transform)
        {
            child.position=new Vector3(-4.7f*currentChild+transform.position.x,transform.position.y,transform.position.z);
            child.transform.localRotation = Quaternion.Euler(0,90,90);
            currentChild++;
        }
    }
}
