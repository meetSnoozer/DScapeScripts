using UnityEngine;

public class colorTrayTrigger : MonoBehaviour
{
    GameObject tutorialHandle;
    level4Tutorial tutorial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tutorialHandle = GameObject.Find("levelTutorial");
        tutorial = tutorialHandle.GetComponent<level4Tutorial>();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Player")
        {
            tutorial.colorAndDigit();
            Destroy(this.gameObject);
        }
    }
}
