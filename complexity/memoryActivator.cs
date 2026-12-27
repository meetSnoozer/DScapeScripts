using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class memoryActivator : MonoBehaviour
{
    public int memory = 5;
    public jumpManager m1;
    //public Text dialogueText,errorTxt;
    //public TMP_Text countTxt;
    level5Tutorial t5;
    GameObject handle;
    bool userTry = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        handle = GameObject.Find("levelHandle");
        t5= handle.GetComponent<level5Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        t5.memStable = memory==1;
    }
    public void jumpStart()
    {
        if (!userTry&&memory>1)
        {
            t5.guideBlock();
            Invoke("delayedSpeech",5f);
            userTry=true;
        }
        m1.memoryCount=memory;
       
        if (memory > 1)
        {
            m1.active = true;
       
        }
        
        m1.resetPos();
        
        
    }
    void delayedSpeech()
    {
        t5.guideBlock2();
    }
    public void memoryIndicator()
    {
        foreach(Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }
        for(int i = 0; i < memory; i++)
        {
            transform.GetChild(i).gameObject.SetActive(true);
        }
        t5.progressIndicator(.5f,.1f);
    }
}
