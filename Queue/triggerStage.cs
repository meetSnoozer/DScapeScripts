using UnityEngine;

public class triggerStage : MonoBehaviour
{
    public level3Tutorial tutorial;
   void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            tutorial.lastStage();
        }
    }
}
