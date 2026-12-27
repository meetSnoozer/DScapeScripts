using UnityEngine;

public class b1Trigger : MonoBehaviour
{
    level4Tutorial tutorial;
    GameObject tutorialHandle;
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
            tutorial.lookAtTree1();
            Destroy(this.gameObject);
        }
    }
}
