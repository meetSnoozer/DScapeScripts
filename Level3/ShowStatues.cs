using UnityEngine;

public class ShowStatues : MonoBehaviour
{
    public statueKeys pedestal1,pedestal2;
    public GameObject statues,statueLights;
    bool finalRound=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (pedestal1.keyIn && pedestal2.keyIn&&!finalRound)
        {
            statues.SetActive(true);
            Invoke("turnLights",1f);
        }
    }
    void turnLights()
    {
        statueLights.SetActive(true);
    }
}
