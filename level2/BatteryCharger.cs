using UnityEngine;

public class BatteryCharger : MonoBehaviour
{
    public blueCharge blueBlock;
    public yellowCharge yellowBlock;
    public redCharge redBlock;
    public whiteCharge whiteBlock;
    float rotation = 0f;
    public bool charging=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (charging)
        {
            rotation+=100f*Time.deltaTime;
            transform.localRotation=Quaternion.Euler(rotation,0f,0f);
        }
    }
}
