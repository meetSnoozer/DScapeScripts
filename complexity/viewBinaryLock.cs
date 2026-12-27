using UnityEngine;

public class viewBinaryLock : MonoBehaviour
{
    GameObject tutorialHandle;
    level4Tutorial tutorial;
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
            tutorial.postOrderChairs();
            Destroy(this.gameObject);
        }
    }
}
