using UnityEngine;
using UnityEngine.UI;

public class l5Dialogue : MonoBehaviour
{
     public Text dialogueBox;
    public GameObject b1,b2;
    public Transform dialogues;
    //public level1CutsceneManager manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("First",3f);
        //First();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void First()
    {
        dialogueBox.gameObject.SetActive(true);
        dialogueBox.text="Look who's here. You are late! Hahahaha!";
        Invoke("Second",10f);
        b1.SetActive(false);
        b2.SetActive(true);
        changeDialogue(0);
        //dialogues.gameObject.SetActive(true);
    }
    void Second()
    {
        dialogueBox.text="What have you done?";
        Invoke("Third",2.5f);
        changeDialogue(1);
        b1.SetActive(true);
        b2.SetActive(false);
    }
    void Third()
    {
        b1.SetActive(false);
        b2.SetActive(true);
        dialogueBox.text="This world is finally mine!";
        Invoke("Fourth",3.5f);
        changeDialogue(2);
    }
    void Fourth()
    {
        b1.SetActive(true);
        b2.SetActive(false);
        dialogueBox.text="It can't be, there has to be a way to reverse this!";
        Invoke("Fifth",3.5f);
        changeDialogue(3);
    }
    void Fifth()
    {
        b1.SetActive(false);
        b2.SetActive(true);
        dialogueBox.text="You can try. I mean, that's all you can do now!";
        Invoke("six",6f);
        changeDialogue(4);
    }
    void six()
    {
        b1.SetActive(false);
        b2.SetActive(false);
        dialogueBox.gameObject.SetActive(false);
    }
    
    void changeDialogue(int line)
    {
        foreach(Transform child in dialogues)
        {
            child.gameObject.SetActive(false);
        }
        dialogues.GetChild(line).gameObject.SetActive(true);
    }
    
    
}
