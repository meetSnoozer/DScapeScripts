using UnityEngine;

public class queueLevelFinish : MonoBehaviour
{
   public level3Tutorial tutorial;
   void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            tutorial.queueBridge();
            Destroy(this.gameObject);
        }
    }
    
}
