using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
public class level3Dialogue : MonoBehaviour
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
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            loaded=true;
            load();
        }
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
            dialogueTxt.text="But wait, this is familiar. This is the lab dumpsite!";
            if (phase == 1)
            {
                changeVoice(1);
                phase++;
            }
        }
        if (timer >= 12f)
        {
            dialogueTxt.text="If he use any gadgets here for his new weapon, the world will be in danger...";
            if (phase == 2)
            {
                changeVoice(2);
                phase++;
            }
        }
        if (timer >= 17f&&!loaded)
        {
            load();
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
    void load()
    {
        StartCoroutine(AsyncLoader("QueueDTLevel"));
    }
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
}
