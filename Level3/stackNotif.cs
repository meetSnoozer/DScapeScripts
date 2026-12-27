using UnityEngine;
using UnityEngine.UI;
public class stackNotif : MonoBehaviour
{
    public level2Tutorial tutorial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            tutorial.notify2Stack();
            Destroy(this.gameObject);
        }
    }
}
