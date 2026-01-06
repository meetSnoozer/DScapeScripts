using UnityEngine;

public class holdItem : MonoBehaviour
{
    public float scrollValue = 0;
    public GameObject placeHolder;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int childrenCount = transform.childCount;
        //int sc = Mouse.current.scroll.ReadValue().y;
        float sc = Input.GetAxis("Mouse ScrollWheel");
        foreach(Transform item in transform){
           item.gameObject.SetActive(false);
           item.transform.position = placeHolder.transform.position;
        }
        if (sc>0&&scrollValue<childrenCount-1)
        {
            
            scrollValue+=sc*10;
        }
        if (sc < 0 && scrollValue > 0)
        {
            scrollValue+=sc*10;
        }
        transform.GetChild((int)scrollValue).gameObject.SetActive(true);
        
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
