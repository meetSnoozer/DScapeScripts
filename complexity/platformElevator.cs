using UnityEngine;

public class platformElevator : MonoBehaviour
{
    public bool active=false;
    float yLevel =.3f;
    bool low=true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (transform.name == "plat")
        {
            yLevel = 10f;
        }
        else
        {
            yLevel = 29f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (active && low)
        {
            if (transform.name == "plat")
            {
                yLevel+=Time.deltaTime*5f;
            if (yLevel >= 20f)
            {
                low=false;
            }   
            }
            else
            {
                 yLevel-=Time.deltaTime*5f;
            if (yLevel <= 19f)
            {
                low=false;
            }   
            }
             
        }
        else if (active && !low)
        {
            if (transform.name == "plat")
            {
                yLevel-=Time.deltaTime*5f;
            if (yLevel <= 10f)
            {
                low=true;
            } 
            }
            else
            {
                yLevel+=Time.deltaTime*5f;
            if (yLevel >= 29f)
            {
                low=true;
            } 
            }
            
        }
        transform.position = new Vector3(transform.position.x,yLevel,transform.position.z);
        
    }
}
