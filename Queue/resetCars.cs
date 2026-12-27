using UnityEngine;

public class resetCars : MonoBehaviour
{
    public Transform carsParent;
    public departingSchedule sched;
    public level3Tutorial tutorial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void resetBlockers()
    {
        sched.reset();
        foreach(Transform car in carsParent)
        {
            cartBlockerScript carScript = car.GetComponent<cartBlockerScript>();
            carScript.resetPosition();
        }
        tutorial.currentProgres = 0f;
        tutorial.percentProgress = 0f;
    }
}
