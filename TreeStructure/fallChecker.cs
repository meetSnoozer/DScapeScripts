using UnityEngine;

public class fallChecker : MonoBehaviour
{
    public Transform respawnPoint;
    public Collider firstStep;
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
        if (other.transform.tag == "Player")
        {
            CharacterController cc = other.gameObject.GetComponent<CharacterController>();
            cc.enabled=false;
            other.transform.position = respawnPoint.position;
            cc.enabled=true;
            firstStep.isTrigger=false;
        }
    }
}
