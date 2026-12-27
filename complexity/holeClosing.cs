using UnityEngine;
using System.Collections.Generic;
public class holeClosing : MonoBehaviour
{
    public int counter = 0;
    List<string> chkList = new List<string> {"red","pink","green","blue"};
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
        if(other.transform.name.Contains("Power Cube")&&other.transform.GetChild(1).name == chkList[counter])
        {
            transform.GetChild(0).gameObject.SetActive(false);
        }
        else
        {
            transform.GetChild(0).gameObject.SetActive(true);
        }
    }
    public void nextTrg()
    {
        counter++;
        Debug.Log(chkList[counter]);
        transform.GetChild(0).gameObject.SetActive(true);
    }
}
