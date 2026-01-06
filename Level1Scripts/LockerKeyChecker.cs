using UnityEngine;
using System.Collections.Generic;
public class LockerKeyChecker : MonoBehaviour
{
    List<string> keys = new List<string>();
    public GameObject door1,door2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        tryOpen();
    }
    public void checkKey(string keyName)
    {
        if (!keys.Contains(keyName))
        {
            keys.Add(keyName);
        }
    }
    void tryOpen()
    {
        if (keys.Count == 4)
        {
            door1.SetActive(false);
            door2.SetActive(false);
        }
    }
}
