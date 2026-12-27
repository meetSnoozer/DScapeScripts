using UnityEngine;

public class finishTutorial1 : MonoBehaviour
{
    public Level1Manager manager;
    public level1Tutorial tutorial;
    public GameObject listChecker,hidingWall,phase1;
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
            //hidingWall.SetActive(true);
            //Destroy(phase1);
            tutorial.finishT1();
            manager.currentMaxPages=6;
            listChecker.SetActive(false);
            Destroy(this.gameObject);
            
        }
    }
}
