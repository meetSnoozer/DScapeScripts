using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
public class endTypingDialogue : MonoBehaviour
{
     public Text script;
    public GameObject introCanvas,lvlCanvas,endSceneObj,endScreen,sfx;
    bool typing=false,finish=false,isReady=false;
    public Level1Manager l1;
    public Camera cam;
    Coroutine effect;
    int phase=0;
    string fullLine;
    public Transform voiceLines;
    public GameObject typeWriter;
    List<GameObject> vlines  = new List<GameObject>();
private List<string> lines = new List<string>()
    {   "After picking up the chip, the whole system lost its purpose.",
        "Atlast, you finally caught up with him. You lived up to the promise of stopping his plans to take over the world.",
        
        "As for your partner - he was eventually caught up by the authorities.",
        "He left too many trails, which are enough to keep him in jail for the rest of his life.",
        "Tired and defleated, you still feel satisfied. As through hardships that we can really learn.",
        "And through sufferring that we can prove ourselves.",  
        "THE END."
    };
    void Start()
    {
        
        foreach(Transform child in voiceLines)
        {
            vlines.Add(child.gameObject);
        }
        
        sfx.SetActive(false);
        script.text="";
        effect= StartCoroutine(typingEffect(lines[phase]));
    }

    // Update is called once per frame
    void Update()
    {
        typeWriter.SetActive(typing);
        
        if (phase >= lines.Count)
        {
            finish = true;
        }

        if (Input.GetKeyDown(KeyCode.Return) && finish && !typing)
        {
            introCanvas.SetActive(false);
            Invoke("StartScene", 1f);
            finish = false;
        }
        else if (Input.GetKeyDown(KeyCode.Space) && typing)
        {
            script.text = lines[phase];
            StopCoroutine(effect);
            typing = false;
            phase++;
            Debug.Log(phase);
        }
        else if (Input.GetKeyDown(KeyCode.Space) && !typing && phase < lines.Count)
        {
            effect = StartCoroutine(typingEffect(lines[phase]));
            changeVoiceLine(phase);
        }
    }
    
    void changeVoiceLine(int phase)
    {
        foreach(Transform child in voiceLines)
        {
            child.gameObject.SetActive(false);
        }
        voiceLines.GetChild(phase).gameObject.SetActive(true);
    }
    
    IEnumerator typingEffect(string line)
    {
        script.text="";
        typing=true;
        foreach(char letter in line.ToCharArray())
        {
            script.text+=letter;
            yield return new WaitForSeconds(.05f);
        }
        typing=false;
        phase++;
    }
    void StartScene()
    {
        cam.enabled=true;
        endSceneObj.SetActive(false);
        endScreen.SetActive(true);
        l1.levelFinish();
        lvlCanvas.SetActive(true);
    }
}
