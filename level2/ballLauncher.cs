using UnityEngine;
using System.Collections.Generic;
public class ballLauncher : MonoBehaviour
{
    public GameObject boolBall,intBall,stringBall,blackBall;
    Transform spawner;
    List<GameObject> balls = new List<GameObject>();
    int counter=0;
    float delay=2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        balls.Add(boolBall);
        balls.Add(intBall);
        balls.Add(stringBall);
        balls.Add(blackBall);
        spawner=transform.GetChild(0);
    }

    // Update is called once per frame
    void Update()
    {
        delay-=Time.deltaTime;
        if (delay <= 0f)
        {
            counter = (counter+1)%4;
            GameObject ball = Instantiate(balls[counter],spawner.position,Quaternion.identity);
            Rigidbody rb = ball.GetComponent<Rigidbody>();
            rb.AddForce(Vector3.right*10f,ForceMode.Impulse);
            delay=2f;
        }
    }
}
