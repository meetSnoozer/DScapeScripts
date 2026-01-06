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
        foreach (Transform item in inventoryPanel)
        {
            Destroy(item.gameObject);
        }
        foreach(Transform child in inventory){
            if(child.name=="Empty"){
                continue;
            }
            GameObject icon = Instantiate(item,inventoryPanel);
            ItemDetails dits = item.GetComponent<ItemDetails>();
            dits.setLabel(child.name);

        }
    }
}
