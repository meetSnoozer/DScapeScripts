using UnityEngine;

public class multiCinematicAnim : MonoBehaviour
{
    float timer =0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer+=Time.deltaTime;
        if (timer >= .5f)
        {
            transform.position=new Vector3(transform.position.x,transform.position.y ,-20.02f);
        }
    }
}
