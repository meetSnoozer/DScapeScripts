using UnityEngine;

public class lessonButtons : MonoBehaviour
{
     public Transform choices;
    public GameObject backButton,nextButton;
    //bool back=false,front=true;
    int cCount;
    int counter=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cCount = choices.childCount;
    }

    // Update is called once per frame
    void Update()
    {
        /*
        nextButton.SetActive(true);
        backButton.SetActive(true);
        if (counter == 0)
        {
            backButton.SetActive(false);
        }
        if (counter == 4)
        {
            nextButton.SetActive(false);
        }
        */
        
    }
    public void nxtLevel()
    {
        
        counter++;
        Debug.Log(counter);
        foreach(Transform child in choices)
        {
            child.gameObject.SetActive(false);
        }
        backButton.SetActive(true);
        choices.GetChild(counter).gameObject.SetActive(true);
        if (counter == cCount - 1)
        {
            nextButton.SetActive(false);
            
        }
    }
    public void prevLevel()
    {Debug.Log(counter);
    
    if (counter <= 0) return;
        counter--;
        
        foreach(Transform child in choices)
        {
            child.gameObject.SetActive(false);
        }
        choices.GetChild(counter).gameObject.SetActive(true);
        nextButton.SetActive(true);
        if (counter == 0)
        {
            backButton.SetActive(false);
        }

    }
    
}
