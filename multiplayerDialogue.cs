using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Photon.Pun;
using System.Collections.Generic;
using System.Collections;
using Photon.Realtime;

public class multiplayerDialogue : MonoBehaviourPunCallbacks
{

      float timer = 0f;
    public TMP_Text dialogueTxt;
    public GameObject dialogueBox;
    bool loaded=false;
    public GameObject LoadingScreen;
    public Image filler;
    //public Transform voices;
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
                //changeVoice(0);
                phase++;
            }
        }
        if (timer >= 8f)
        {
            dialogueTxt.text="I think I'm back in space, but not quiet how I remembered it!";
            if (phase == 1)
            {
                //changeVoice(1);
                phase++;
            }
        }
        if (timer >= 16f)
        {
            dialogueTxt.text="But this... this course is somewhat familiar. Its somewhat similar to some obstacles I ran throught.";
            if (phase == 2)
            {
                //changeVoice(2);
                phase++;
            }
        }if (timer >= 22f)
        {
            dialogueTxt.text="But this time, I'm not alone.";
   
        }
        if (timer >= 28f)
        {
            dialogueTxt.text="We have to work together.";
         
        }
    }

  /*
    void changeVoice(int phase)
    {
        foreach(Transform child in voices)
        {
            child.gameObject.SetActive(false);
        }
        voices.GetChild(phase).gameObject.SetActive(true);
    }
  */
/*
    IEnumerator AsyncLoader(string sc)
    {
        AsyncOperation loading = SceneManager.LoadSceneAsync(sc);
        LoadingScreen.SetActive(true);
        
        while (!loading.isDone)
        {
            float loadPercent = Mathf.Clamp01(loading.progress/0.9f);
            filler.fillAmount=loadPercent;
            yield return null;
        }
        LoadingScreen.SetActive(false);
        
    }
*/
}
