using UnityEngine;
using System.Collections.Generic;
public class KeySlots : MonoBehaviour
{
    //public Transform slot1,slot2,slot3,slot4;
    List<string> keys = new List<string>();
    Transform key;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.childCount > 0)
        {
            key = transform.GetChild(0);
        key.position = transform.position;
        }
        
    }
    public void insertKey(Transform keyObject,Transform keySlot)
    {
        keyObject.SetParent(keySlot);
        LockerKeyChecker checker = transform.parent.GetComponent<LockerKeyChecker>();
        checker.checkKey(keyObject.name);
    }
}
