using UnityEngine;

public class holdItem : MonoBehaviour
{
    public float scrollValue = 0;
    public GameObject placeHolder;
    public Transform inventoryImgSlot;
    string heldItem="";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
{
    float sc = Input.GetAxis("Mouse ScrollWheel");

    // ONLY execute if the player actually scrolled
    if (sc != 0f)
    {
        int childrenCount = transform.childCount;

        // 1. Update the index (Clamped between 0 and last child)
        // sc > 0 is scroll up, sc < 0 is scroll down
        if (sc > 0) scrollValue--;
        else if (sc < 0) scrollValue++;

        // Minecraft style wrap-around: 
        // If you go past the end, go to the start, and vice versa
        if (scrollValue >= childrenCount) scrollValue = 0;
        if (scrollValue < 0) scrollValue = childrenCount - 1;

        // 2. Update the visuals
        UpdateHeldItemVisuals();
    }
}

// Move the visual logic here so you can call it from Start() or when dropping items
void UpdateHeldItemVisuals()
{
    for (int i = 0; i < transform.childCount; i++)
    {
        Transform item = transform.GetChild(i);
        if (i == (int)scrollValue)
        {
            item.gameObject.SetActive(true);
            item.transform.localPosition = Vector3.zero;
            item.position = placeHolder.transform.position;
            item.rotation = Quaternion.identity; // Cleaner than new Quaternion(0,0,0,0)
            heldItem = item.name;
            foreach(Transform child in inventoryImgSlot)
                {
                    child.gameObject.SetActive(false);
                }
                if (heldItem.Contains("Empty"))
                {
                    inventoryImgSlot.GetChild(0).gameObject.SetActive(true);
                }
                if (heldItem.Contains("key"))
                {
                    inventoryImgSlot.GetChild(1).gameObject.SetActive(true);
                }
                ;

        }
        else
        {
            item.gameObject.SetActive(false);
        }
    }
}
    public Transform getCurrentHeld()
    {
        if (transform.GetChild((int)scrollValue).name != "Empty")
        {
            return transform.GetChild((int)scrollValue);
        }
        else
        {
            return null;
        }
    }
    public void transferHeldObject(Transform parent)
    {
        if (transform.GetChild((int)scrollValue).name!="Empty")
        {
        transform.GetChild((int)scrollValue).SetParent(parent);
        scrollValue-=1;
        }
    }
    public void destroyHeldObject()
    {
        if (transform.GetChild((int)scrollValue).name != "Empty")
        {
            Destroy(transform.GetChild((int)scrollValue));
        }
    }
}
