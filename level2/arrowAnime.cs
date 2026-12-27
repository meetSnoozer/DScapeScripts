using UnityEngine;

public class arrowAnime : MonoBehaviour
{
    float timer = .5f;
    Vector3 pos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
         timer-=Time.deltaTime;
        if (timer >= 0f)
        {
            transform.position += new Vector3(0,5*Time.deltaTime,0);
        }
        if (timer < 0f)
        {
            transform.position -= new Vector3(0,5*Time.deltaTime,0);
        }
        if (timer <= -.5f)
        {
            timer=.5f;
            transform.position=pos;
        }
        ;
    }
}
