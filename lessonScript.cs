using UnityEngine;

public class lessonScript : MonoBehaviour
{
    public Transform displays;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void openListLessons()
    {
        foreach(Transform child in displays)
        {
            child.gameObject.SetActive(false);
        }
        displays.GetChild(1).gameObject.SetActive(true);
    }
    public void openStack()
    {
        foreach(Transform child in displays)
        {
            child.gameObject.SetActive(false);
        }
        displays.GetChild(2).gameObject.SetActive(true);
    }
    public void openQueue(){
	foreach(Transform child in displays)
        {
            child.gameObject.SetActive(false);
        }
        displays.GetChild(3).gameObject.SetActive(true);

   }
   public void openTree()
    {
        foreach(Transform child in displays)
        {
            child.gameObject.SetActive(false);
        }
        displays.GetChild(4).gameObject.SetActive(true);
    }
    public void openComp(){
	foreach(Transform child in displays)
        {
            child.gameObject.SetActive(false);
        }
        displays.GetChild(5).gameObject.SetActive(true);

   }

    
}
