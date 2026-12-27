using UnityEngine;

public class queueTutorial1 : MonoBehaviour
{
    GameObject tutorialMain;
    level3Tutorial tutorial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tutorialMain = GameObject.Find("Manager");
        tutorial=tutorialMain.GetComponent<level3Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            tutorial.intro2Conveyor();
        }
    }
}
