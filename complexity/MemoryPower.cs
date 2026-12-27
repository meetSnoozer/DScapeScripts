using UnityEngine;

public class MemoryPower : MonoBehaviour
{
     memoryActivator mem;
    public holeClosing cls;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject obj = GameObject.Find("Guide Button");
        mem = obj.GetComponent<memoryActivator>();
        //GameObject cObj = GameObject.Find("cls");
        //cls=cObj.GetComponent<holeClosing>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerExit(Collider other)
    {
        if(other.transform.name.Contains("Power Cube"))
        {
            mem.memory -=1;
            mem.memoryIndicator();
            cls.nextTrg();
        }
    }
}
