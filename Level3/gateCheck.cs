using UnityEngine;

public class gateCheck : MonoBehaviour
{
    GameObject manager;
    level2Tutorial tutorial;
    public statueKeys key1,key2;
    public Animator ani1,ani2;
    public bool gogogo=false;
    float animTimer=0f;
    bool lookAt = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager=GameObject.Find("Manager");
        tutorial = manager.GetComponent<level2Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        if (key1.keyIn && key2.keyIn)
        {
            gogogo=true;
            
        }
        if (gogogo&&animTimer<=1f)
        {
            animTimer+=Time.deltaTime;
            if (!lookAt)
            {
                tutorial.GoToStatues();
                lookAt=true;
            }
        }
        ani1.Play("gate1",0,animTimer);
        ani2.Play("New Animation",0,animTimer);
    }
}
