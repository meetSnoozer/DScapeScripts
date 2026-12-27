using UnityEngine;

public class buildZone : MonoBehaviour
{
    public level1Tutorial tutorial;
    public GameObject arrow;
    float timer = .5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer-=Time.deltaTime;
        if (timer >= 0f)
        {
            arrow.transform.position -= new Vector3(0,15*Time.deltaTime,0);
        }
        if (timer < 0f)
        {
            arrow.transform.position += new Vector3(0,15*Time.deltaTime,0);
        }
        if (timer <= -.5f)
        {
            timer=.5f;
        }
        ;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            Destroy(this.gameObject);
        }
    }
    void OnDestroy()
    {
        tutorial.startListTutorial();
    }
}
