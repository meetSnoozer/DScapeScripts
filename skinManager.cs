using UnityEngine;

public class skinManager : MonoBehaviour
{
    public GameObject headHolder,skinHolder;
    string selectedSkin;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectedSkin = PlayerPrefs.GetString("favSkin","nSkin");
        switch(selectedSkin){
            case "nSkin":
                setSkin("Regular Scientist");
                break;
            case "dSkin":
                setSkin("Detective");
                break;
            case "gSkin":
                setSkin("Gangsta Scientist");
                break;
            case "pSkin":
                setSkin("Police");
                break;
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void setSkin(string skinName)
    {
        foreach(Transform child in headHolder.transform)
        {
            if(child.transform.name==skinName)
            {
                child.gameObject.SetActive(true);
            }
            else
            {
                child.gameObject.SetActive(false);
            }
        }
        foreach(Transform child in skinHolder.transform)
        {
            if(child.transform.name==skinName||child.transform.name=="GrabLine")
            {
                child.gameObject.SetActive(true);
            }
            else
            {
                child.gameObject.SetActive(false);
            }
        }
    }
    public void setSkin2Gangsta()
    {
        setSkin("Gangsta Scientist");
        PlayerPrefs.SetString("favSkin","gSkin");
    }
    public void setSkin2Normal()
    {
        setSkin("Regular Scientist");
        PlayerPrefs.SetString("favSkin","nSkin");
    }
    public void setSkin2Police()
    {
        setSkin("Police");
        PlayerPrefs.SetString("favSkin","pSkin");
    }
    public void setSkin2Detective()
    {
        setSkin("Detective");
        PlayerPrefs.SetString("favSkin","dSkin");
    }
}
