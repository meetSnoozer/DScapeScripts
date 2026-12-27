using UnityEngine;

public class queueDoorDespawner : MonoBehaviour
{
    GameObject delayedDestroyObj;
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.name.Contains("GuideDoors"))
        {
            Destroy(other.gameObject);
        }
        if (other.transform.name.Contains("GuideColors"))
        {
            delayedDestroyObj = other.gameObject;
            Invoke("destroyLater",2f);
        }
    }
    void destroyLater()
    {
        Destroy(delayedDestroyObj);
    }
}
