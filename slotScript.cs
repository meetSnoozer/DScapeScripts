using UnityEngine;

public class slotScript : MonoBehaviour
{
    public GameObject item;
    public Transform inventory;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void insertPanel(){
        GameObject obj = Instantiate(item,inventory);
    }
}
