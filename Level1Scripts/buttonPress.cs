using UnityEngine;

public class buttonPress : MonoBehaviour
{
    bool active = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void activate()
    {
        active = true;
    }
    public void deactivate()
    {
        active=false;
    }
    public bool getStatus()
    {
        return active;
    }
    public void addValue()
    {
        lockScreen displayScreen = transform.parent.transform.GetComponent<lockScreen>();
        displayScreen.updateValue(transform.name);
    }
}
