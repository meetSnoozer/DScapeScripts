using UnityEngine;

public class tubeMove : MonoBehaviour
{
    float timer =3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timer <= 0f)
        {
            Destroy(this.gameObject);
        }
        timer-=Time.deltaTime;
        Vector3 pos = transform.position;
        pos.x+=7.5f*Time.deltaTime;
        transform.position = pos;
    }
    void OnTriggerEnter(Collider other)
    {
        
    }
}
