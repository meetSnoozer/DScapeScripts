using UnityEngine;
using System.Collections.Generic;
public class contentCheck : MonoBehaviour
{
    public List<string> balls = new List<string>();
    string category;
    public bool sorted=false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        category = transform.name;
    }

    // Update is called once per frame
    void Update()
    {
        foreach(string ball in balls)
        {
            if (!ball.Contains(category))
            {
                sorted=false;
                break;
            }
            
            sorted=true;
        }
        if (balls.Count == 0)
        {
            sorted=false;
        }
    }
    void OnTriggerEnter(Collider other){
        string tmp = "";
        balls.Add(other.name);
        foreach(string ball in balls)
        {
            tmp+=ball;
        }
    }
    public void clearList()
    {
        balls.Clear();
    }
}
