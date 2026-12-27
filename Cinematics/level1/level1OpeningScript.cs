using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
public class level1OpeningScript : MonoBehaviour
{
    public Camera cam;
    public Text script;
    public GameObject introCanvas,timeLine;
    bool typing=false,finish=false,isReady=false;
    Coroutine effect;
    int phase=0;
    string fullLine;
    public Transform voiceLines;
    public GameObject typeWriter;
    List<GameObject> vlines  = new List<GameObject>();
private List<string> lines = new List<string>()
    {
        "In a dimly lit space laboratory, we spent years developing a revolutionary neural chip designed to treat severe psychological conditions like PTSD. It is able to rewrite trauma at its source.",
        "But genius and ambition rarely coexist peacefully.",
         "As I see this chip as salvation for millions...",
         "My peer sees control over billions.",
         "If I only I know what he's planning...",
         "I should've hold back the development",  
        "I could've stopped him from the start..."
    };
    void Start()
    {
        foreach(Transform child in voiceLines)
        {
            vlines.Add(child.gameObject);
        }
        script.text="";
        effect= StartCoroutine(typingEffect(lines[phase]));
    }

    // Update is called once per frame
    void Update()
    {
        typeWriter.SetActive(typing);
        if (phase == 7)
            {
                finish=true;
            }
        if (Input.GetKeyDown(KeyCode.Space) && finish&&!typing)
        {
            introCanvas.SetActive(false);
            Invoke("StartScene",.3f);
            finish=false;
        }
        if (Input.GetKeyDown(KeyCode.Space)&&typing)
        {
            
            script.text=lines[phase];
            StopCoroutine(effect);
            typing=false;
            phase++;
            Debug.Log(phase);
            //isReady=true;
            
        }
        else if (Input.GetKeyDown(KeyCode.Space)&&!typing)
        {
            effect= StartCoroutine(typingEffect(lines[phase]));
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
        timeLine.SetActive(true);
        cam.transform.position -= cam.transform.forward * 1f;
    }
}
