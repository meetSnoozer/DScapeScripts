using UnityEngine;

public class glowSpin : MonoBehaviour
{
    bool zhit=false;
    float timer = 1f;
    Vector3 pos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pos = transform.position;
    }

    // Update is called once per frame
    void Update()
    { 
        float radius = .3f;  // Radius of the circle
    float speed = 5.0f;   // Speed of rotation (radians per second)

    Vector3 center = new Vector3(0, 0, 0); // Center point of the circle

    float x = center.x + Mathf.Cos(timer) * radius;
    float z = center.z + Mathf.Sin(timer) * radius;

    transform.position = new Vector3(pos.x-x, transform.position.y+.1f*Time.deltaTime, pos.z-z);

    timer += Time.deltaTime * speed;
    }
    void OnTriggerEnter(Collider other)
    {
        Destroy(this.gameObject);
    }
}
