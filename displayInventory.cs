using UnityEngine;

public class displayInventory : MonoBehaviour
{
    public Transform inventory;
    public Transform inventoryPanel;
    public GameObject item;
    //public GameObject itemIcon; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        displayItems();
    }
    void displayItems(){
        int counter=0;
        foreach (Transform olditem in inventoryPanel)
        {
            Destroy(olditem.gameObject);
        }
        foreach(Transform child in inventory){

            GameObject icon = Instantiate(item,inventoryPanel);
            ItemDetails dits = icon.GetComponent<ItemDetails>();
            dits.setLabel(child.name);

        }
    }
}
