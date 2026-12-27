using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class IconSelector : MonoBehaviour
{
    public Transform SelectionIcons,displayIcons;
    public FirebaseScript fScript;
    int cIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cIndex = PlayerPrefs.GetInt("currentIcon",0);
        initDisplay(cIndex);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void iconSelect(){
        GameObject clickedButton = EventSystem.current.currentSelectedGameObject;
        int childIndex = clickedButton.transform.GetSiblingIndex();
        Debug.Log(childIndex);
        cIndex = childIndex;
        foreach (Transform item in SelectionIcons)
        {
            Image target = item.GetChild(1).GetComponent<Image>();
            target.color=new Color(111f / 255f, 111f / 255f, 111f / 255f, 1.0f);
        }
        SelectionIcons.GetChild(childIndex).GetChild(1).GetComponent<Image>().color = Color.white;
        
    }
    void initDisplay(int ind){
        foreach (Transform item in SelectionIcons)
        {
            Image target = item.GetChild(1).GetComponent<Image>();
            target.color=new Color(111f / 255f, 111f / 255f, 111f / 255f, 1.0f);
        }
        SelectionIcons.GetChild(ind).GetChild(1).GetComponent<Image>().color = Color.white;
    }
    public void UpdateDisplay(){
        foreach(Transform item in displayIcons){
            item.gameObject.SetActive(false);
        }
        displayIcons.GetChild(cIndex).gameObject.SetActive(true);
        gameObject.SetActive(false);
        PlayerPrefs.SetInt("currentIcon",cIndex);
        fScript.updateIcon(cIndex);
    }
}
