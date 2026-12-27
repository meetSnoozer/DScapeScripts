using UnityEngine;

public class libFinalDOor : MonoBehaviour
{
    public libraryLock l1,l2,l3,l4;
    public bool opened = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (l1.unlocked && l2.unlocked && l3.unlocked && l4.unlocked)
        {
            opened=true;
        }
        if (opened)
        {
            transform.position = new Vector3(transform.position.x,transform.position.y,transform.position.z-Time.deltaTime*5f);
        }
    }
}
