using UnityEngine;

public class libBattery : MonoBehaviour
{
    public GameObject bulbs;
    GameObject tutorialHandle;
    level4Tutorial tutorial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tutorialHandle = GameObject.Find("levelTutorial");
        tutorial = tutorialHandle.GetComponent<level4Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PowerOn()
    {
        bulbs.SetActive(true);
        transform.GetChild(0).gameObject.SetActive(true);
        tutorial.lightActive=true;
    }
}
