using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class showAvailableSkins : MonoBehaviour
{
    List<string> skinList = new List<string>();
    string skins;
    public Level1Manager manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        skins = manager.skins;
        Debug.Log(skins);
        skins = PlayerPrefs.GetString("skins");
        skinList.Add("Regular Skin");
        foreach(Transform child in transform)
        {
            if (!skins.Contains(child.transform.name)&&child.transform.name!="Regular Skin")
            {
                Button button = child.transform.GetComponent<Button>();
                button.interactable = false;
            }
           if (skins.Contains(child.transform.name))
            {
                Button button = child.transform.GetComponent<Button>();
                button.interactable = true;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
