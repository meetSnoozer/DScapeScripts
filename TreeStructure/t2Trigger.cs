using UnityEngine;

public class t2Trigger : MonoBehaviour
{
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
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Player")
        {
            tutorial.viewTree2();
            Destroy(this.gameObject);
        }
    }
}
