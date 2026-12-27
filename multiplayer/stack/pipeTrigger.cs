using UnityEngine;

public class pipeTrigger : MonoBehaviour
{
    public slideMovementScript slidesc,slide2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.name.Contains("Player"))
        {
            slidesc.resetPos();
            slide2.resetPos();
            //slidesc.enabled = false;
            //slide2.enabled = false;
        }
    }
}
