using UnityEngine;
using System.Collections.Generic;
public class ballHandler : MonoBehaviour
{
    public List<GameObject> balls = new List<GameObject>();
    public alternativeExit exit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.name.Contains("Ball"))
        {
            balls.Add(other.gameObject);
        }
    }
    public void ClearBalls()
    {
        foreach(GameObject ball in balls)
        {
            if (ball != null)
            {
                Destroy(ball);
            }
            
            
        }
        balls.Clear();
        exit.resetList();
    }
}
