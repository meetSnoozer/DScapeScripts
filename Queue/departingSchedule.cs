using UnityEngine;
using System.Collections.Generic;
public class departingSchedule : MonoBehaviour
{
    int index=0;
    List<string> schedule = new List<string>{"yellow cart","red cart","blue cart","green cart"};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.GetChild(0).gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void reset()
    {
        index=0;
        foreach(Transform child in transform)
            {
                child.gameObject.SetActive(false);
            }
            transform.GetChild(index).gameObject.SetActive(true);
    }
    public bool checkCart(string name)
    {
        if (name == schedule[index])
        {
            index=(index+1)%4;
            foreach(Transform child in transform)
            {
                child.gameObject.SetActive(false);
            }
            transform.GetChild(index).gameObject.SetActive(true);
            
            return true;
        }
        return false;
    }
}
