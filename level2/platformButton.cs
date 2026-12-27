using UnityEngine;
using UnityEngine.UI;
public class platformButton : MonoBehaviour
{
     public AudioSource clickSoundFxSource;
    public AudioClip clickSoundFxClip;
    public indexHandle handler;
    public GameObject platformParent;
    public ballHandler balls;
    string nm;
    public doorOpen4 opener;
    GameObject errorObject;
    Text errorTxt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject err = GameObject.Find("err");
        errorObject = err.transform.GetChild(0).gameObject;
        errorTxt=errorObject.transform.GetChild(1).GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpdatePlatform()
    {int index = handler.index;
        clickSoundFxSource.PlayOneShot(clickSoundFxClip);
        if (!opener.complete)
        {
            errorObject.SetActive(true);
            errorTxt.text = "Error: System is not ready";
            Invoke("killText",2f);
        }
        else if (index>4||index<0)
        {
            errorObject.SetActive(true);
            errorTxt.text = "Error: Index out of Bounds";
            Invoke("killText",2f);
        }
        else
        {
            int active = 0;
        switch (transform.name)
        {
            case "Yellow":
                nm = "yellow";
                active=0;
                break;
            case "Red":
                active=1;
                nm="red";
                break;
            case "Blue":
                active=2;
                nm="blue";
                break;
        }
        
        Transform currentPlatform = platformParent.transform.GetChild(index);
        currentPlatform.name=nm;
        foreach(Transform child in currentPlatform)
        {
                if (!child.name.Contains("Text"))
                {
                    child.gameObject.SetActive(false);
                }
            
        } 
        currentPlatform.GetChild(active).gameObject.SetActive(true);
        }
        opener.tryOpen();
    }
    void killText()
    {
        errorObject.SetActive(false);
        errorTxt.text = "";
    }
}
