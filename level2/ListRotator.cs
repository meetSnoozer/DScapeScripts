using UnityEngine;

public class ListRotator : MonoBehaviour
{
    public chargerScript charger;
    public GameObject listWheel;
    float rotation = 0f;
    float newTarget=0f;
    bool rotating = false;
    public BatteryCharger bcharger;
    public blueCharge blueBlock;
    public yellowCharge yellowBlock;
    public redCharge redBlock;
    public whiteCharge whiteBlock;
    bool fullyCharged = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        fullyCharged = blueBlock.turnedOn&&redBlock.turnedOn&&yellowBlock.turnedOn&&whiteBlock.turnedOn;
        listWheel.transform.localRotation = Quaternion.Euler(rotation,0f,0f);
        
        if (!fullyCharged)
        {
            tryRotation();
        }
        if (fullyCharged)
        {
            keepRotating();
        }

    }
    void tryRotation()
    {
        if (rotation < newTarget)
        {
            rotation+=50f*Time.deltaTime;
            rotating = true;
        }
        else
        {
            rotating=false;
        }
    }
    public void startRotating()
    {
        if (!rotating)
        {
            newTarget+=90f;
        }
        
    }
    void keepRotating()
    {
        rotation+=500f*Time.deltaTime;
        charger.powerOn=true;
    }
}
