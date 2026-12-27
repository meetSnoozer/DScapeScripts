using UnityEngine;

public class showPrice : MonoBehaviour
{
    public HanoiRingScripts h1,h2,h3,h4,h5;
    public GameObject priceObj,manager;
    level2Tutorial tutorial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = GameObject.Find("Manager");
        tutorial = manager.GetComponent<level2Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        checkStats();
    }
    void checkStats()
    {
        if (h2.holderName == "Stand" && h3.holderName == "Stand" && h4.holderName == "Stand" && h5.holderName == "Stand")
        {
            priceObj.SetActive(true);
            tutorial.getHanoiKey();
            Destroy(this.gameObject);
        }
    }
}
