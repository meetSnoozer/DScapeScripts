using UnityEngine;
using UnityEngine.UI;

public class level1Dialogue : MonoBehaviour
{
    public Text dialogueBox;
    public GameObject b1,b2,chip;
    public Transform dialogues;
    public level1CutsceneManager manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        First();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void First()
    {
        dialogueBox.text="We're done now, we can start the human trials! What do you mean \"change of plans\"";
        Invoke("Second",3.88f);
        dialogues.gameObject.SetActive(true);
    }
    void Second()
    {
        dialogueBox.text="The faster we finish trials, the more we can help!";
        Invoke("Third",4f);
        changeDialogue(1);
    }
    void Third()
    {
        b1.SetActive(false);
        b2.SetActive(true);
        dialogueBox.text="Just do what I say...";
        Invoke("Fourth",2.2f);
        changeDialogue(2);
    }
    void Fourth()
    {
        b1.SetActive(true);
        b2.SetActive(false);
        dialogueBox.text="BUT I DONT'T UNDERSTAND WHYYYYYYY!?!";
        Invoke("Fifth",3.1f);
        changeDialogue(3);
    }
    void Fifth()
    {
        b1.SetActive(false);
        b2.SetActive(true);
        dialogueBox.text="CAN'T YOU SEE? IT'S OUR CHANCE TO TAKE THE WORLD!!";
        Invoke("six",4.5f);
        changeDialogue(4);
    }
    void six()
    {
        b1.SetActive(true);
        b2.SetActive(false);
        dialogueBox.text="THAT'S NOT THE POINT OF THIS CHIP!!! We designed this to help people with psychological trauma, not to cause more! We are supposed to beat the system man, not join them!";
        Invoke("seven",18.5f);
        changeDialogue(5);
    }
    void seven()
    {
        b1.SetActive(false);
        b2.SetActive(true);
        dialogueBox.text="After all they've done to us? If we cure them, then what? They are just gonna go back to war, or doing whatever they want! By controlling them we can save them from themselves, at the cost of getting everything we want of course! BWAHAHAHAHA!";
        Invoke("eight",20.4f);
        changeDialogue(6);
    }
    void eight()
    {
        b1.SetActive(true);
        b2.SetActive(false);
        dialogueBox.text="Shut Up! We're done with this! I'm gonna call ---";
        Invoke("nine",3.4f);
        changeDialogue(7);
    }
    void nine()
    {
        b1.SetActive(false);
        b2.SetActive(true);
        dialogueBox.text="YOU WILL NOT MESS UP MY PLANS!!!";
        Invoke("ten",5f);
        changeDialogue(8);
    }
    void ten()
    {
        b1.SetActive(false);
        b2.SetActive(false);
        dialogueBox.text="";
        Invoke("ilibin",6.3f);
    }
    void ilibin()
    {
        chip.SetActive(false);
        Invoke("loadlevel",3f);
    }
    void loadlevel()
    {
        manager.load();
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
