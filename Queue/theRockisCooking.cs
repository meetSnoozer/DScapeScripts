using UnityEngine;

public class theRockisCooking : MonoBehaviour
{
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
        if (other.name.Contains("Cart") || other.name.Contains("cart"))
        {
            Destroy(this.gameObject);
            Destroy(other.gameObject);
        }
    }
}
