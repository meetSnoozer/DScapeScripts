using UnityEngine;

public class loadingTrigger : MonoBehaviour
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
        if(other.transform.name=="Memory Card"||other.transform.name=="Tablet")
        {
            transform.GetChild(1).gameObject.SetActive(true);
            Debug.Log("Memory");
            other.gameObject.SetActive(false);
        }
    }
    public void loadClue()
    {
        transform.GetChild(1).gameObject.SetActive(true);
        Invoke("openClues",.5f);
    }
    public void unload()
    {
        transform.GetChild(1).gameObject.SetActive(false);
        transform.parent.GetChild(1).gameObject.SetActive(false);

    }
    void openClues()
    {
        transform.GetChild(1).gameObject.SetActive(false);
        transform.parent.GetChild(1).gameObject.SetActive(true);

    }
}
