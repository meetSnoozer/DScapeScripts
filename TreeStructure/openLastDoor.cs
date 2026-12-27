using UnityEngine;

public class openLastDoor : MonoBehaviour
{
    public GameObject door;
    bool active = false;
    Vector3 pos;
    float timer= 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pos=door.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (active && timer < 3f)
        {
            //door.transform.position = new Vector3(door.transform.position.x,door.transform.position.y,door.transform.position.z+5f*Time.deltaTime);
            pos = new Vector3(pos.x,pos.y,pos.z+5f*Time.deltaTime);
            door.transform.position=pos;
            timer+=Time.deltaTime;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Player")
        {
            active=true;
        }
    }
}
