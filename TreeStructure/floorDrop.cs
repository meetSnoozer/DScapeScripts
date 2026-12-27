using UnityEngine;

public class floorDrop : MonoBehaviour
{
    GameObject tHandle,sup;
    level4Tutorial tutorial;
    void Start()
    {
        tHandle = GameObject.Find("levelTutorial");
        tutorial = tHandle.GetComponent<level4Tutorial>();
        sup = GameObject.Find("floorSup");
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.name == "Player")
        {
            tutorial.inorderSteps();
            sup.SetActive(false);
        }
    }
}
