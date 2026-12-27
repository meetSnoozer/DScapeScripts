using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class l4dialogue : MonoBehaviour
{
     float timer = 0f;
    public TMP_Text dialogueTxt;
    public GameObject dialogueBox;
    bool loaded=false;
    public GameObject LoadingScreen;
    public Image filler;
    public Transform voices;
    int phase = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer+=Time.deltaTime;
        if (timer >= 4.5f)
        {
            dialogueBox.SetActive(true);
            if (phase == 0)
            {
                changeVoice(0);
                phase++;
            }
        }
        if (timer >= 8f)
        {
            dialogueTxt.text="Oh A library! It's been a while";
            if (phase == 1)
            {
                changeVoice(1);
                phase++;
            }
        }
        if (timer >= 12f)
        {
            dialogueTxt.text="I wish I can stay for a while, but the faith of humanity can't be delayed...";
            if (phase == 2)
            {
                changeVoice(2);
                phase++;
            }
        }
        if (timer >= 17f&&!loaded)
        {
            //load();
            loaded=true;
        }
    }

    void changeVoice(int phase)
    {
        foreach(Transform child in voices)
        {
            child.gameObject.SetActive(false);
        }
        voices.GetChild(phase).gameObject.SetActive(true);
    }
    
    
}
