using UnityEngine;

public class engine : MonoBehaviour
{
    float speed = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(transform.position.x,transform.position.y,transform.position.z+speed*Time.deltaTime);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.name == "checker")
        {
            speed=0f;
        }
    }
}
