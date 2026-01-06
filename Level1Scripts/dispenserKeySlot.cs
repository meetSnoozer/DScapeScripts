using UnityEngine;

public class dispenserKeySlot : MonoBehaviour
{
    public dispenseBlock dispenser;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void checkKey(Transform key)
    {
        if(key.name=="Dispenser Key")
        {
            key.SetParent(transform);
            key.position = transform.position;
            dispenser.switchOn();
        }
    }
}
