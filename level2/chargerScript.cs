using UnityEngine;

public class chargerScript : MonoBehaviour
{   
    public level1Tutorial tutorial;
    public bool powerOn=false;
    bool notif=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!notif && powerOn)
        {
            tutorial.chargingT();
            notif=true;
        }
    }
    //chargedKey
    public void ChargeKey(Transform key)
    {
        if (powerOn)
        {
            key.tag="chargedKey";
            Renderer renderer = key.transform.GetComponent<Renderer>();
            renderer.material.color = Color.green;
        }
    }
}
