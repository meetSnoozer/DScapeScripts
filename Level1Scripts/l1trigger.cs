using UnityEngine;

public class l1trigger : MonoBehaviour
{
    public level1Tutorial t1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.name.Contains("Player"))
        {
            if (t1 != null)
            {
                t1.startListTutorial();
            }
            
            Destroy(transform.parent.gameObject);
        }
    }
}
